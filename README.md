Project Name: ASP.NET MVC Website – Movies Store (Sample)

Owner: Lam

Priority: High

Status: In Progress

⸻

1. MỤC TIÊU DỰ ÁN

Xây dựng website mẫu hoàn chỉnh để học & tham khảo, gồm:
	•	CRUD Movies
	•	CRUD Genres
	•	Upload hình
	•	Shopping cart
	•	Checkout
	•	Login / Register
	•	EF Core Database
	•	Admin panel đơn giản

⸻

2. PHẠM VI CÔNG VIỆC (SCOPE)

A. Backend (ASP.NET Core MVC + EF Core)
	•	Setup cấu trúc dự án MVC
	•	Tạo Models: Movie, Genre, CartItem, Order, OrderDetail
	•	Viết Controllers và Actions
	•	Tạo ViewModels nếu cần
	•	Upload file bằng IFormFile
	•	Session Shopping Cart
	•	Tích hợp Identity Login/Register

⸻

B. Database (EF Core + SQL Server)
	•	Tạo DbContext
	•	Cấu hình các mối quan hệ
	•	Tạo migrations
	•	Update database
	•	Seed data mẫu

⸻

C. Frontend (Razor View)
	•	Các trang:
	•	Movies (Index, Create, Edit, Delete, Details)
	•	Genres (Index, Create, Edit, Delete)
	•	Cart (Add, Remove, Update)
	•	Checkout
	•	Layout + Bootstrap

⸻

D. Chức năng chính
	•	CRUD Movies & Genres
	•	Upload hình phim
	•	Giỏ hàng (session-based)
	•	Thanh toán & lưu Order vào DB
	•	Login / Logout / Role Admin