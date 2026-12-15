@echo off
setlocal
cd /d "%~dp0"
set "MAYCHU=.\SQLEXPRESS01"
if not "%~2"=="" set "MAYCHU=%~2"
set "SQLCMD=sqlcmd"
where sqlcmd >nul 2>nul
if errorlevel 1 set "SQLCMD=%ProgramFiles%\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE"
if not "%~1"=="" if /I not "%~1"=="INSTALL" goto help
"%SQLCMD%" -S "%MAYCHU%" -E -C -I -l 8 -b -f 65001 -i "Database\De05_QuanLyThuVien_SQL2022.sql"
if errorlevel 1 exit /b 1
echo CSDL QuanLyThuVien_De05_Moi san sang. Mo QuanLyThuVien.sln trong Visual Studio va nhan F5.
echo Tai khoan demo: de05_admin / ThuVien@2026
exit /b 0

:help
echo Su dung: CaiDat.cmd INSTALL [MayChu]
exit /b 1
