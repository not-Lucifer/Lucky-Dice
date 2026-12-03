// Tiny static server for a Unity WebGL build compressed with Brotli.
// Usage: node server.js <buildDir> <port>
const http = require("http");
const fs = require("fs");
const path = require("path");

const root = path.resolve(process.argv[2]);
const port = parseInt(process.argv[3] || "8080", 10);

const types = {
  ".html": "text/html; charset=utf-8",
  ".js": "application/javascript",
  ".wasm": "application/wasm",
  ".data": "application/octet-stream",
  ".css": "text/css",
  ".png": "image/png",
  ".ico": "image/x-icon",
  ".json": "application/json",
};

http.createServer((req, res) => {
  let urlPath = decodeURIComponent(req.url.split("?")[0]);
  if (urlPath.endsWith("/")) urlPath += "index.html";
  const filePath = path.join(root, urlPath);
  if (!filePath.startsWith(root) || !fs.existsSync(filePath) || fs.statSync(filePath).isDirectory()) {
    res.writeHead(404);
    res.end("not found");
    return;
  }
  const headers = {};
  let ext = path.extname(filePath);
  if (ext === ".br") {
    headers["Content-Encoding"] = "br";
    ext = path.extname(filePath.slice(0, -3));
  } else if (ext === ".gz") {
    headers["Content-Encoding"] = "gzip";
    ext = path.extname(filePath.slice(0, -3));
  }
  headers["Content-Type"] = types[ext] || "application/octet-stream";
  res.writeHead(200, headers);
  fs.createReadStream(filePath).pipe(res);
}).listen(port, "127.0.0.1", () => console.log("serving " + root + " on http://127.0.0.1:" + port));
