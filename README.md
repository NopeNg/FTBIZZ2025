# WebNetCore
# Mở Manage Nuget Packages..
## Install Packages EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Design
- Microsoft.EntityFrameworkCore.Tools
## Install Packages Microsoft.Extensions.Configuration: Dùng để đọc config file hoặc json file
- Microsoft.Extensions.Configuration.FileExtensions
- Microsoft.Extensions.Configuration.Json

#Note:
- Setup Start project:WebNetCore.Data
- Vào Package manager console chọn Default Project: WebNetCore.Data
- Dùng lệnh:
PM> Add-Migration Initial (Để tạo ra file Migration)
PM> Remove-Migration (Để xóa file Migration)
PM> update-database (Để tạo bảng dữ liệu database)

## Install Identity
- Microsoft.AspNetCore.Identity.EntityFrameworkCore

- Setup Start project:WebNetCore.Data
- Vào Package manager console chọn Default Project: WebNetCore.Data
- Dùng lệnh:
PM> add-migration AspNetCoreIdentityDatabase (Để tạo ra file Migration)
PM> update-database (Để tạo bảng dữ liệu database)

## Cài seft SSL certificate
- Mở Power Shell và nhập:
 PS> New-SelfSignedCertificate -Subject "baonguyen.com" -TextExtension @("2.5.29.17={text}DNS=baonguyen.com&IPAddress=192.168.0.200&IPAddress=::1")
- Mở Run > mmc > File > Add/Remove Snap-ins > chọn Sertificates > Add > Computer account > Finish > OK	 
- Copy baonguyen.com từ (Console Root > Certificates > Personal) chuyển tới (Console Root > Trusted Root Certificates Authorities > Certificates) 
- Mở IIS > chọn Website > Mở Edit Bindings.. > Edit > Chọn SSL certificates > OK

## Cài đặt swagger tool API trong Manage Nuget Packages
- Install Packages Swashbuckle.AspNetCore

## Cài đặt AutoMapper cho FTSvnNetCore.Bussiness
b1. Mở Package Manager Console trong Visual Studio.
b2. Chọn dự án FTSvNNetCoreBusiness từ dropdown.
b3. Chạy lệnh sau để cài đặt AutoMapper:
	- Install-Package AutoMapper
	- Install-Package AutoMapper.Extensions.Microsoft.DependencyInjection (không cần cài nếu AutoMapper version 13 trở đi )

## Cài đặt gửi mail
B1. Mở Package Manager Console trong Visual Studio.
B2. Chọn dự án Share 
B2. cài đặt các pakage sau:
	- Install-Package MailKit: 4.17.0 ( khi cài mail kit thì cài những cài dưới )
	- Install-Package MimeKit: 4.17.0
	- BouncyCastle.Cryptography.2.6.2
	- MailKit.4.17.0
	- MimeKit.4.17.0
	- System.Security.Cryptography.Pkcs.10.0.0
	- Microsoft.Extensions.Options : khi cài đặt cái này thì đi kèm với 3 cái dưới
	- Microsoft.Extensions.DependencyInjection.Abstractions.10.0.9
	- Microsoft.Extensions.Options.10.0.9
	- Microsoft.Extensions.Primitives.10.0.9

## Cài FirebaseAdmin.3.6.0 trong FTSvn.Bussiness và FTSvnWeb.Api
Updates:
	- System.CodeDom.6.0.0 -> System.CodeDom.7.0.0
Installing:
	- FirebaseAdmin.3.6.0
	- Google.Api.Gax.4.13.1
	- Google.Api.Gax.Rest.4.13.1
	- Google.Apis.1.73.0
	- Google.Apis.Auth.1.73.0
	- Google.Apis.Core.1.73.0
	- System.Management.7.0.2

