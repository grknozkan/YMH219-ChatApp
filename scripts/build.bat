@echo off
echo ========================================================
echo   YMH219 ChatApp - Proje Derleme Scripti
echo ========================================================
cd ..
dotnet build YMH219-ChatApp.sln -c Release
if %ERRORLEVEL% EQU 0 (
    echo.
    echo [BASARILI] Tum projeler basariyla derlendi!
) else (
    echo.
    echo [HATA] Derleme sirasinda bir hata olustu.
)
pause
