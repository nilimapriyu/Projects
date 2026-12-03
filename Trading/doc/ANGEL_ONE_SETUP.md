# Angel One SmartAPI Integration

### Automated Morning Login via TOTP
Angel One requires 2FA authentication daily. TradePulse AI includes automated TOTP generation via `Otp.NET`:
1. Obtain your **TOTP Secret Key** from your Angel One profile QR code setup.
2. Enter your **Client Code**, **PIN**, **API Key**, and **TOTP Secret** in the Settings Modal.
3. Every morning before market open, the bot computes the 6-digit TOTP code and logs in automatically.

### Paper Trading Toggle
To test without financial risk, keep the bot in **Paper Mode**. Orders execute virtually against real-time market quotes.
