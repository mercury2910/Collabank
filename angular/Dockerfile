# Sử dụng image node:alpine làm base
FROM node:16.20.2

# Đặt thư mục làm việc trong container
WORKDIR /app/frontend

# Sao chép tất cả các tệp từ thư mục hiện tại vào container
COPY . .

EXPOSE 4200

# Cài đặt Angular CLI và các dependencies
RUN npm install -g @angular/cli@16
RUN npm install --legacy-peer-deps

# Chạy ứng dụng Angular
CMD ["ng", "serve", "--host", "0.0.0.0", "--port", "4200", "--disable-host-check"]