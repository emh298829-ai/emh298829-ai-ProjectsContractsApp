@echo off
chcp 65001 >nul
echo جاري تجميع المنظومة كملف تنفيذي مستقل (win-x64)...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish_win64
echo تم الانتهاء! ستجد الملف التنفيذي داخل مجلد publish_win64
pause
