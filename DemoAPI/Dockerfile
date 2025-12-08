# Stage 1: Build
FROM node:22-alpine AS builder
WORKDIR /app

# Copy file thư viện
COPY package.json package-lock.json* ./
RUN npm cache clean --force
RUN npm install

# Copy source code
COPY . .

# --- KHU VỰC QUAN TRỌNG NHẤT ---
# Nhận biến từ docker-compose tại đây, ngay trước lệnh build
ARG NEXT_PUBLIC_API_URL
ENV NEXT_PUBLIC_API_URL=${NEXT_PUBLIC_API_URL}

# In ra màn hình console lúc build để kiểm tra xem nó nhận được chưa (Debug)
RUN echo "Building with API URL: $NEXT_PUBLIC_API_URL"

RUN npm run build
# -------------------------------

# Stage 2: Runner
FROM node:22-alpine AS runner
WORKDIR /app

ENV NODE_ENV=production

COPY --from=builder /app/public ./public
COPY --from=builder /app/.next/static ./.next/static
COPY --from=builder /app/.next/standalone ./

EXPOSE 3000
CMD ["node", "server.js"]