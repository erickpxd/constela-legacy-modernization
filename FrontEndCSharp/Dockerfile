FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 7193 7194

#Certificado para o https.
COPY ./cert.pfx /app/cert.pfx

ENV ASPNETCORE_Kestrel__Certificates__Default__Password="123456"
ENV ASPNETCORE_Kestrel__Certificates__Default__Path="/app/cert.pfx"

ENTRYPOINT ["dotnet", "FrontEndCSharp.dll"]
