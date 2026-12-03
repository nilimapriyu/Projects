using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace RecruitmentCrm.Application.Services;

public static class PdfTextExtractor
{
    public static string ExtractText(byte[] pdfBytes)
    {
        try
        {
            var rawLatin = Encoding.Latin1.GetString(pdfBytes);

            // 1. Map Font Names (e.g. F1, F2, F3) to their Font Object IDs
            var fontObjMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var fontMatches = Regex.Matches(rawLatin, @"\/([Ff]\d+)\s+(\d+)\s+0\s+R");
            foreach (Match m in fontMatches)
            {
                fontObjMap[m.Groups[1].Value] = m.Groups[2].Value;
            }

            // 2. For each Font Object ID, find its /ToUnicode Stream Object ID
            var fontToUnicodeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kvp in fontObjMap)
            {
                var objRegex = new Regex($@"\b{kvp.Value}\s+0\s+obj(.*?)endobj", RegexOptions.Singleline);
                var objMatch = objRegex.Match(rawLatin);
                if (objMatch.Success)
                {
                    var tuMatch = Regex.Match(objMatch.Groups[1].Value, @"\/ToUnicode\s+(\d+)\s+0\s+R");
                    if (tuMatch.Success)
                    {
                        fontToUnicodeMap[kvp.Key] = tuMatch.Groups[1].Value;
                    }
                }
            }

            // 3. Extract and Decompress All Streams
            var streamMatches = Regex.Matches(rawLatin, @"stream[\r\n]+(?<content>.*?)[\r\n]+endstream", RegexOptions.Singleline);
            var decompressedStreams = new List<byte[]>();

            foreach (Match m in streamMatches)
            {
                var contentBytes = Encoding.Latin1.GetBytes(m.Groups["content"].Value);
                byte[] decomp = TryDecompressZlib(contentBytes) ?? contentBytes;
                decompressedStreams.Add(decomp);
            }

            // Extract CMaps
            var cmaps = new List<Dictionary<string, string>>();
            foreach (var stream in decompressedStreams)
            {
                var str = Encoding.Latin1.GetString(stream);
                if (str.Contains("beginbfchar") || str.Contains("beginbfrange"))
                {
                    cmaps.Add(ParseCMap(str));
                }
            }

            var mergedCMap = new Dictionary<string, string>();
            foreach (var cmap in cmaps)
            {
                foreach (var kvp in cmap)
                {
                    if (!mergedCMap.ContainsKey(kvp.Key))
                        mergedCMap[kvp.Key] = kvp.Value;
                }
            }

            // Map font names to their specific CMaps
            var fontCMaps = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            // Heuristic for Liberation / TrueType embedded subsets:
            // Match larger CMaps to body font (F2) and bold font (F1), single-char CMaps to symbol font (F3)
            var sortedCMaps = cmaps.OrderByDescending(c => c.Count).ToList();
            if (sortedCMaps.Count >= 2)
            {
                // Typically F2 is regular body (most chars), F1 is bold headings, F3 is bullets
                fontCMaps["F2"] = sortedCMaps[0];
                fontCMaps["F1"] = sortedCMaps[1];
                if (sortedCMaps.Count > 2) fontCMaps["F3"] = sortedCMaps[2];
            }

            var sb = new StringBuilder();
            foreach (var stream in decompressedStreams)
            {
                var str = Encoding.Latin1.GetString(stream);
                if (!str.Contains("BT") || !str.Contains("ET"))
                {
                    var simpleMatches = Regex.Matches(str, @"\(([^)]+)\)\s*Tj");
                    foreach (Match sm in simpleMatches)
                    {
                        sb.AppendLine(sm.Groups[1].Value);
                    }
                    continue;
                }

                // Split stream into font switches and text operations
                var tokens = Regex.Split(str, @"(\/[Ff]\d+\s+[\d\.]+\s+Tf|<[0-9A-Fa-f\s]+>\s*Tj|\[.*?\]\s*TJ|T\*)", RegexOptions.Singleline);
                var activeCMap = fontCMaps.ContainsKey("F1") ? fontCMaps["F1"] : (cmaps.Count > 0 ? cmaps[0] : mergedCMap);

                foreach (var token in tokens)
                {
                    var fontMatch = Regex.Match(token, @"\/([Ff]\d+)\s+[\d\.]+\s+Tf");
                    if (fontMatch.Success)
                    {
                        var fn = fontMatch.Groups[1].Value;
                        if (fontCMaps.TryGetValue(fn, out var cm))
                        {
                            activeCMap = cm;
                        }
                        else
                        {
                            activeCMap = mergedCMap;
                        }
                        continue;
                    }

                    // Hex Tj
                    var hexTj = Regex.Match(token, @"<([0-9A-Fa-f\s]+)>\s*Tj");
                    if (hexTj.Success)
                    {
                        var cleanHex = Regex.Replace(hexTj.Groups[1].Value, @"\s+", "").ToUpperInvariant();
                        sb.AppendLine(DecodeHexWithCMap(cleanHex, activeCMap, mergedCMap));
                        continue;
                    }

                    // TJ array
                    var tjArr = Regex.Match(token, @"\[(?<content>.*?)\]\s*TJ", RegexOptions.Singleline);
                    if (tjArr.Success)
                    {
                        var inner = tjArr.Groups["content"].Value;
                        var hexParts = Regex.Matches(inner, @"<([0-9A-Fa-f\s]+)>");
                        if (hexParts.Count > 0)
                        {
                            var lineSb = new StringBuilder();
                            foreach (Match hp in hexParts)
                            {
                                var cleanHex = Regex.Replace(hp.Groups[1].Value, @"\s+", "").ToUpperInvariant();
                                lineSb.Append(DecodeHexWithCMap(cleanHex, activeCMap, mergedCMap));
                            }
                            sb.AppendLine(lineSb.ToString());
                        }
                        else
                        {
                            var textParts = Regex.Matches(inner, @"\(([^)]+)\)");
                            foreach (Match tp in textParts)
                            {
                                sb.Append(tp.Groups[1].Value);
                            }
                            sb.AppendLine();
                        }
                        continue;
                    }

                    // Plain Tj
                    var plainTj = Regex.Match(token, @"\(([^)]+)\)\s*Tj");
                    if (plainTj.Success)
                    {
                        sb.AppendLine(plainTj.Groups[1].Value);
                    }
                }
            }

            var result = CleanAndMergeLines(sb.ToString());
            if (result.Length > 50)
            {
                return result;
            }

            // Fallback
            var words = Regex.Matches(rawLatin, @"[a-zA-Z0-9@.+-_]{3,}");
            return string.Join(" ", words.Take(500).Select(w => w.Value));
        }
        catch
        {
            return Encoding.UTF8.GetString(pdfBytes);
        }
    }

    private static string CleanAndMergeLines(string rawText)
    {
        var rawLines = rawText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                              .Select(l => l.Trim())
                              .Where(l => l.Length > 0)
                              .ToList();

        var merged = new List<string>();
        for (int i = 0; i < rawLines.Count; i++)
        {
            var line = rawLines[i];

            // If line is just a bullet symbol, attach it to next line
            if ((line == "•" || line == "-" || line == "*") && i + 1 < rawLines.Count)
            {
                merged.Add("• " + rawLines[i + 1]);
                i++;
                continue;
            }

            // If previous line was a candidate name in uppercase (e.g. NAMRATA MORE), don't merge next line into it!
            bool prevIsNameHeader = merged.Count > 0 &&
                merged[^1].Length >= 3 && merged[^1].Length <= 35 &&
                Regex.IsMatch(merged[^1], @"^[A-Z\s\.]+$") &&
                !Regex.IsMatch(merged[^1], @"^(?:PROFESSIONAL|TECHNICAL|EDUCATION|PROJECT|EXPERIENCE|SUMMARY)", RegexOptions.IgnoreCase);

            // If previous line ends with a colon (e.g. "Technologies:", "Frontend:"), merge with continuation
            if (merged.Count > 0 && (merged[^1].EndsWith(":") || merged[^1].EndsWith(",")) &&
                !line.StartsWith("•") && !line.StartsWith("-") && !line.StartsWith("*") &&
                !Regex.IsMatch(line, @"^(?:PROFESSIONAL|TECHNICAL|EDUCATION|PROJECT|EXPERIENCE|SUMMARY)", RegexOptions.IgnoreCase))
            {
                merged[^1] = merged[^1] + " " + line;
                continue;
            }

            // If current line does not end with punctuation and next line is a continuation (not a bullet, not a heading, not a date, not a title)
            if (merged.Count > 0 && !prevIsNameHeader &&
                !line.StartsWith("•") && !line.StartsWith("-") && !line.StartsWith("*") &&
                !Regex.IsMatch(line, @"^(?:PROFESSIONAL|TECHNICAL|EDUCATION|PROJECT|EXPERIENCE|SUMMARY)", RegexOptions.IgnoreCase) &&
                !line.Contains(" | ") && !line.Contains(" – ") &&
                !merged[^1].EndsWith(".") && !merged[^1].EndsWith(":") && !merged[^1].EndsWith("|"))
            {
                merged[^1] = merged[^1] + " " + line;
            }
            else
            {
                merged.Add(line);
            }
        }

        return string.Join("\n", merged);
    }

    private static byte[]? TryDecompressZlib(byte[] data)
    {
        try
        {
            using var msInput = new MemoryStream(data);
            using var zlib = new ZLibStream(msInput, CompressionMode.Decompress);
            using var msOutput = new MemoryStream();
            zlib.CopyTo(msOutput);
            return msOutput.ToArray();
        }
        catch
        {
            try
            {
                using var msInput = new MemoryStream(data);
                using var deflate = new DeflateStream(msInput, CompressionMode.Decompress);
                using var msOutput = new MemoryStream();
                deflate.CopyTo(msOutput);
                return msOutput.ToArray();
            }
            catch
            {
                return null;
            }
        }
    }

    private static Dictionary<string, string> ParseCMap(string cmapText)
    {
        var map = new Dictionary<string, string>();
        var matches = Regex.Matches(cmapText, @"<([0-9A-Fa-f]+)>\s*<([0-9A-Fa-f]+)>");
        foreach (Match m in matches)
        {
            var src = m.Groups[1].Value.ToUpperInvariant();
            var dstHex = m.Groups[2].Value;
            try
            {
                byte[] raw = Convert.FromHexString(dstHex);
                var val = raw.Length >= 2 && raw.Length % 2 == 0
                    ? Encoding.BigEndianUnicode.GetString(raw)
                    : Encoding.Latin1.GetString(raw);
                map[src] = val;
            }
            catch
            {
            }
        }
        return map;
    }

    private static string DecodeHexWithCMap(string hex, Dictionary<string, string> cmap, Dictionary<string, string> fallbackCMap)
    {
        var sb = new StringBuilder();
        int step = (cmap.Keys.Any(k => k.Length == 4)) ? 4 : 2;

        for (int i = 0; i < hex.Length; i += step)
        {
            if (i + step <= hex.Length)
            {
                var code = hex.Substring(i, step);
                if (cmap.TryGetValue(code, out var val))
                {
                    sb.Append(val);
                }
                else if (fallbackCMap != null && fallbackCMap.TryGetValue(code, out var valF))
                {
                    sb.Append(valF);
                }
                else if (step == 4 && code.StartsWith("00") && cmap.TryGetValue(code[2..], out var val2))
                {
                    sb.Append(val2);
                }
                else if (step == 4 && code.StartsWith("00") && byte.TryParse(code[2..], System.Globalization.NumberStyles.HexNumber, null, out var b))
                {
                    sb.Append((char)b);
                }
                else
                {
                    sb.Append(" ");
                }
            }
        }
        return sb.ToString();
    }
}
