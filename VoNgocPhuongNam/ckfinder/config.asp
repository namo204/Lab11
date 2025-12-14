<script runat="server" language="VBScript">
' Cho phép upload ảnh lớn
Server.ScriptTimeout = 120

' -------------------------------
' ✅ BẬT CKFinder
' -------------------------------
function CheckAuthentication()
    ' ⚠️ Cho phép upload (chỉ dùng trong dev)
    CheckAuthentication = true
end function

' -------------------------------
' ✅ CẤU HÌNH THƯ MỤC LƯU ẢNH
' -------------------------------
Dim CKFinder_Config
Set CKFinder_Config = Server.CreateObject("Scripting.Dictionary")

' URL ảnh truy cập từ trình duyệt
Dim baseUrl
baseUrl = "/Uploads/Images/"   ' ✅ Đảm bảo thư mục này có thật

' Đường dẫn vật lý trên máy chủ
Dim baseDir
baseDir = Server.MapPath(baseUrl) & "\"

' -------------------------------
' ✅ TẠO CẤU HÌNH CƠ BẢN
' -------------------------------
Dim Thumbnails, Images
Set Thumbnails = Server.CreateObject("Scripting.Dictionary")
Thumbnails.Add "url", baseUrl & "_thumbs"
Thumbnails.Add "directory", baseDir & "_thumbs"
Thumbnails.Add "enabled", true
Thumbnails.Add "maxWidth", 150
Thumbnails.Add "maxHeight", 150
Thumbnails.Add "quality", 80
CKFinder_Config.Add "Thumbnails", Thumbnails

Set Images = Server.CreateObject("Scripting.Dictionary")
Images.Add "maxWidth", 1600
Images.Add "maxHeight", 1200
Images.Add "quality", 80
Images.Add "component", "Auto"
CKFinder_Config.Add "Images", Images

' -------------------------------
' ✅ CẤU HÌNH KIỂU TỆP (resource types)
' -------------------------------
Dim ResourceTypes(0)
Set ResourceTypes(0) = DefineResourceType( _
    "Images", _
    baseUrl, _
    baseDir, _
    0, _
    "bmp,gif,jpeg,jpg,png,webp,jfif", _   ' ✅ thêm .jfif vào danh sách cho phép
    "" _
)
CKFinder_Config.Add "ResourceType", ResourceTypes

' Helper function
Function DefineResourceType(name, url, directory, maxSize, allowedExtensions, deniedExtensions)
    Dim ResourceType
    Set ResourceType = Server.CreateObject("Scripting.Dictionary")
    ResourceType.Add "name", name
    ResourceType.Add "url", url
    ResourceType.Add "directory", directory
    ResourceType.Add "maxSize", maxSize
    ResourceType.Add "allowedExtensions", allowedExtensions
    ResourceType.Add "deniedExtensions", deniedExtensions
    Set DefineResourceType = ResourceType
End Function

' -------------------------------
' ⚙️ CÀI ĐẶT KHÁC
' -------------------------------
CKFinder_Config.Add "CheckDoubleExtension", True
CKFinder_Config.Add "DisallowUnsafeCharacters", True
CKFinder_Config.Add "EnableCsrfProtection", True
CKFinder_Config.Add "CheckSizeAfterScaling", True

' 🔍 BẬT DEBUG (tạm thời để xem lỗi upload nếu có)
Dim CKFinder_Debug
CKFinder_Debug = true

</script>

<!-- Gắn plugin mặc định -->
<!-- #INCLUDE file="plugins/imageresize/plugin.asp" -->
<!-- #INCLUDE file="plugins/fileeditor/plugin.asp" -->
