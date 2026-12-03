const http = require('http');
const fs = require('fs');
const path = require('path');

const PORT = process.env.PORT || 4300;
const DIAGRAM_FILE = path.join(__dirname, 'workflow.mmd');

let clients = [];

// Watch diagram file for real-time live updates
let debounceTimer = null;
fs.watch(DIAGRAM_FILE, (eventType) => {
  if (eventType === 'change') {
    if (debounceTimer) clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => {
      try {
        const content = fs.readFileSync(DIAGRAM_FILE, 'utf8');
        console.log(`[Flowchart Sync] 🔄 workflow.mmd updated on disk (${new Date().toLocaleTimeString()}). Broadcasting to ${clients.length} connected UI clients...`);
        clients.forEach(client => {
          client.write(`data: ${JSON.stringify({ type: 'file-changed', content })}\n\n`);
        });
      } catch (err) {
        console.error('Error reading diagram file:', err);
      }
    }, 150);
  }
});

const server = http.createServer((req, res) => {
  // CORS
  res.setHeader('Access-Control-Allow-Origin', '*');
  res.setHeader('Access-Control-Allow-Methods', 'GET, POST, OPTIONS');
  res.setHeader('Access-Control-Allow-Headers', 'Content-Type');

  if (req.method === 'OPTIONS') {
    res.writeHead(204);
    res.end();
    return;
  }

  const url = new URL(req.url, `http://${req.headers.host}`);

  // 1. SSE Endpoint for Real-time Auto-Update
  if (url.pathname === '/api/events') {
    res.writeHead(200, {
      'Content-Type': 'text/event-stream',
      'Cache-Control': 'no-cache',
      'Connection': 'keep-alive'
    });

    res.write(`data: ${JSON.stringify({ type: 'connected', message: 'Live Hot-Reload Active' })}\n\n`);
    clients.push(res);

    req.on('close', () => {
      clients = clients.filter(c => c !== res);
    });
    return;
  }

  // 2. Diagram Read / Write API
  if (url.pathname === '/api/diagram') {
    if (req.method === 'GET') {
      try {
        const content = fs.readFileSync(DIAGRAM_FILE, 'utf8');
        res.writeHead(200, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({ content }));
      } catch (e) {
        res.writeHead(500, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({ error: e.message }));
      }
      return;
    } else if (req.method === 'POST') {
      let body = '';
      req.on('data', chunk => body += chunk);
      req.on('end', () => {
        try {
          const parsed = JSON.parse(body);
          if (parsed && typeof parsed.content === 'string') {
            fs.writeFileSync(DIAGRAM_FILE, parsed.content, 'utf8');
            console.log(`[Flowchart Sync] 💾 Saved UI changes back to workflow.mmd (${parsed.content.length} bytes).`);
            res.writeHead(200, { 'Content-Type': 'application/json' });
            res.end(JSON.stringify({ success: true, timestamp: new Date().toISOString() }));
          } else {
            res.writeHead(400, { 'Content-Type': 'application/json' });
            res.end(JSON.stringify({ error: 'Invalid content payload' }));
          }
        } catch (e) {
          res.writeHead(500, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ error: e.message }));
        }
      });
      return;
    }
  }

  // 3. Static File Serving (index.html, styles, scripts)
  let filePath = path.join(__dirname, url.pathname === '/' ? 'index.html' : url.pathname);
  if (!fs.existsSync(filePath) || fs.statSync(filePath).isDirectory()) {
    filePath = path.join(__dirname, 'index.html');
  }

  const ext = path.extname(filePath);
  const mimeTypes = {
    '.html': 'text/html',
    '.js': 'text/javascript',
    '.css': 'text/css',
    '.json': 'application/json',
    '.svg': 'image/svg+xml',
    '.png': 'image/png'
  };

  const contentType = mimeTypes[ext] || 'text/plain';

  fs.readFile(filePath, (err, content) => {
    if (err) {
      res.writeHead(404, { 'Content-Type': 'text/plain' });
      res.end('404 Not Found');
    } else {
      res.writeHead(200, { 'Content-Type': contentType });
      res.end(content);
    }
  });
});

server.listen(PORT, () => {
  console.log(`
============================================================
🚀 RECRUITMENT CRM - LIVE PROCESS FLOWCHART SERVER RUNNING
============================================================
👉 Local UI URL:      http://localhost:${PORT}
📁 Diagram File:     ${DIAGRAM_FILE}
🔄 Auto Live-Reload: Active (Any change to workflow.mmd or UI updates instantly)
============================================================
  `);
});

