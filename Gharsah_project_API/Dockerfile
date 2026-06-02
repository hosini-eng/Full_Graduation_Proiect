# «·„—Õ·… «·√Ê·Ï: Build
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#WORKDIR /src

# «‰”Œ ﬂ· «·„·›« 
#COPY . .

# «” ⁄«œ… «·Õ“„
#RUN dotnet restore "Gharsah_project_API.csproj"

# »‰«¡ Ê‰‘— «·„‘—Ê⁄
#RUN dotnet publish "Gharsah_project_API.csproj" -c Release -o /app/publish

# «·„—Õ·… «·À«‰Ì…: Runtime
#FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
#WORKDIR /app

# ‰”Œ «·„·›«  «·„‰‘Ê—… „‰ «·„—Õ·… «·”«»ﬁ…
#COPY --from=build /app/publish .

# › Õ «·»Ê— 
#EXPOSE 5000

# ‰ﬁÿ… «·»œ«Ì…
#ENTRYPOINT ["dotnet", "Gharsah_project_API.dll"]


# ============ „—Õ·… «·»‰«¡ ============ 
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#WORKDIR /src

# ‰”Œ „·›«  «·„‘«—Ì⁄
#COPY Gharsah_project_API/Gharsah_project_API.csproj ./Gharsah_project_API/
#COPY GharsaBusinessLayer/GharsaBusinessLayer.csproj ./GharsaBusinessLayer/
#COPY GharsahDataAccess/GharsahDataAccess.csproj ./GharsahDataAccess/
# «” ⁄«œ… «·‹ NuGet Packages
#RUN dotnet restore ./Gharsah_project_API/Gharsah_project_API.csproj

# ‰”Œ »«ﬁÌ «·„·›« 
#COPY ../GharsaBusinessLayer ./GharsaBusinessLayer
#COPY ../GharsahDataAccess ./GharsahDataAccess
#COPY . ./Gharsah_project_API

# »‰«¡ Ê‰‘— «·„‘—Ê⁄
#WORKDIR /src/Gharsah_project_API
#RUN dotnet publish Gharsah_project_API.csproj -c Release -o /app/publish

# ============ „—Õ·… «· ‘€Ì· ============ 
#FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
#WORKDIR /app
#COPY --from=build /app/publish .
#ENTRYPOINT ["dotnet", "Gharsah_project_API.dll"]


# ========= «·„—Õ·… 1: «·»‰«¡ =========
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#WORKDIR /src

# ‰”Œ „·›«  «·„‘«—Ì⁄ ›ﬁÿ √Ê·« ·«” ⁄«œ… «·Õ“„ ( ”—Ì⁄ «·»‰«¡)
#COPY ["Gharsah_project_API/Gharsah_project_API.csproj", "Gharsah_project_API/"]
#COPY ["GharsahDataAccess/GharsahDataAccess.csproj", "GharsahDataAccess/"]
#COPY ["GharsaBusinessLayer/GharsaBusinessLayer.csproj", "GharsaBusinessLayer/"]

# «” ⁄«œ… «·Õ“„
#RUN dotnet restore "Gharsah_project_API/Gharsah_project_API.csproj"

# ‰”Œ »«ﬁÌ „·›«  «·„‘—Ê⁄
#COPY . .
#
#  ⁄ÌÌ‰ „Ã·œ «·⁄„· ··„‘—Ê⁄ «·—∆Ì”Ì
#WORKDIR /src/Gharsah_project_API

# ‰‘— «·„‘—Ê⁄ ›Ì Ê÷⁄ Release
#RUN dotnet publish -c Release -o /app/publish

# ========= «·„—Õ·… 2:  ‘€Ì· «· ÿ»Ìﬁ =========
#FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime
#WORKDIR /app

# ‰”Œ «·„·›«  «·„‰‘Ê—… „‰ „—Õ·… «·»‰«¡
#COPY --from=build /app/publish .

# › Õ «·»Ê—  «·«› —«÷Ì (Ì„ﬂ‰  €ÌÌ—Â Õ”» ≈⁄œ«œ«  „‘—Ê⁄ﬂ)
#EXPOSE 80

# «·√„— «·«› —«÷Ì · ‘€Ì· «· ÿ»Ìﬁ
#ENTRYPOINT ["dotnet", "Gharsah_project_API.dll"]


# «·„—Õ·… «·√Ê·Ï: «·»‰«¡
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# ‰”Œ „·›«  «·„‘«—Ì⁄ Ê«” —Ã«⁄ «·Õ“„
COPY ["Gharsah_project_API/Gharsah_project_API.csproj", "Gharsah_project_API/"]
COPY ["GharsaBusinessLayer/GharsaBusinessLayer.csproj", "GharsaBusinessLayer/"]
RUN dotnet restore "Gharsah_project_API/Gharsah_project_API.csproj"

# ‰”Œ »ﬁÌ… «·„·›«  Ê»‰«¡ «·„‘—Ê⁄
COPY . .
WORKDIR /src/Gharsah_project_API
RUN dotnet publish -c Release -o /app/publish

# «·„—Õ·… «·À«‰Ì…: «· ‘€Ì·
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

#  ÕœÌœ «·„‰›–Ì‰ (HTTP + HTTPS)
EXPOSE 5000
EXPOSE 5001

#  ‘€Ì· «· ÿ»Ìﬁ „⁄  ÕœÌœ ⁄‰«ÊÌ‰ «·«” „«⁄
#ENTRYPOINT ["dotnet", "Gharsah_project_API.dll", "--urls", "http://+:5000;https://+:5001"]
ENTRYPOINT ["dotnet", "Gharsah_project_API.dll", "--urls", "http://+:5000"]
