FROM oven/bun1.4 AS development-dependencies-env
COPY . /app
WORKDIR /app
RUN bun ci

FROM oven/bun1.4 AS production-dependencies-env
COPY ./package.json package-lock.json /app/
WORKDIR /app
RUN bun ci --omit=dev

FROM oven/bun1.4 AS build-env
COPY . /app/
COPY --from=development-dependencies-env /app/node_modules /app/node_modules
WORKDIR /app
RUN bun run build

FROM oven/bun1.4
COPY ./package.json package-lock.json /app/
COPY --from=production-dependencies-env /app/node_modules /app/node_modules
COPY --from=build-env /app/build /app/build
WORKDIR /app
CMD ["bun", "run", "start"]
