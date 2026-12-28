import http.server, socketserver, os
os.chdir('/home/asuka/Documents/Top-academy/NetLounge/_promo/sw')
class H(http.server.SimpleHTTPRequestHandler):
    def end_headers(self):
        self.send_header('Cache-Control','no-store')
        super().end_headers()
    def log_message(self,*a): pass
socketserver.TCPServer.allow_reuse_address=True
with socketserver.TCPServer(('127.0.0.1',8798),H) as s: s.serve_forever()
