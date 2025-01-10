FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
ARG TARGETARCH

WORKDIR /source
COPY --link . .
WORKDIR /source/Epitech.TSec901.Stg1.Api

RUN dotnet restore -a $TARGETARCH
RUN dotnet publish --no-restore -a $TARGETARCH -o /app


# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
EXPOSE 8080
WORKDIR /app
COPY --link --from=build /app .
USER $APP_UID
ENTRYPOINT ["./Epitech.TSec901.Stg1.Api"]
