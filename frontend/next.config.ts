import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  eslint: {
    ignoreDuringBuilds: true,
  },
  typescript: {
    ignoreBuildErrors: true,
  },
  output: 'standalone',
  async rewrites() {
    return [
      {
        source: "/api/:path*",
        destination: "http://api:5123/api/:path*", // Proxy to Backend in Docker
      },
      {
        source: "/hubs/:path*",
        destination: "http://api:5123/hubs/:path*", // Proxy for SignalR Hubs
      }
    ];
  },
};

export default nextConfig;
