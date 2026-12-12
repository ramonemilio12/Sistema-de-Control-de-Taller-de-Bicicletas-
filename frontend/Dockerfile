# -----------------------------------------------------------------------------
# Imagen del frontend. Construcción en dos etapas:
#   1) "build"  -> compila la app React + TypeScript con Node.
#   2) "final"  -> sirve los archivos estáticos con Nginx y hace de proxy
#                  hacia la API (así el navegador no necesita CORS).
# El contexto de construcción es la carpeta "frontend".
# -----------------------------------------------------------------------------

FROM node:24-alpine AS build
WORKDIR /app

# Se copian primero los manifiestos para aprovechar la caché de Docker.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .

# Durante el "build", Vite incrusta la URL de la API en el bundle.
# En Docker se usa una ruta relativa "/api" que Nginx redirige a la API.
ARG VITE_API_URL=/api
ENV VITE_API_URL=$VITE_API_URL
RUN npm run build

# ----------------------------- Imagen final ----------------------------------
FROM nginx:alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
