FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Enquiry.API/*.csproj Enquiry.API/
RUN dotnet restore Enquiry.API/Enquiry.API.csproj

COPY . .
WORKDIR /src/Enquiry.API

RUN dotnet publish Enquiry.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

ENV PORT=80
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "Enquiry.API.dll"]
