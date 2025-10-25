CREATE DATABASE QL_TIEMSACH;
GO

USE QL_TIEMSACH;
GO

-- 1. Bảng TACGIA (Authors)
CREATE TABLE TACGIA (
	MATG CHAR(10) PRIMARY KEY,
	TENTG NVARCHAR(30),
	DIACHI NVARCHAR(30),
	DIENTHOAI VARCHAR(10)
);

-- 2. Bảng KHACHHANG (Customers)
CREATE TABLE KHACHHANG (
	MAKH CHAR(10) PRIMARY KEY,
	HOTEN NVARCHAR(30),
	TAIKHOAN NVARCHAR(30),
	MATKHAU VARCHAR(30),
	EMAIL VARCHAR(30),
	DIACHIKH NVARCHAR(30), 
	DIENTHOAIKH VARCHAR(10),
	NGAYSINH DATE
);

-- 3. Bảng DONDATHANG (Orders)
CREATE TABLE DONDATHANG (
	MADONHANG CHAR(10) PRIMARY KEY,
	TINHTRANGIAOHANG NVARCHAR(30),
	NGAYDAT DATE,
	NGAYGIAO DATE,
	MAKH CHAR(10),
	FOREIGN KEY (MAKH) REFERENCES KHACHHANG(MAKH)
);

-- 4. Bảng CHUDE (Book Topics)
CREATE TABLE CHUDE (
	MACD CHAR(10) PRIMARY KEY,
	TENCHUDE NVARCHAR(30)
);

-- 5. Bảng NHAXUATBAN (Publishers)
CREATE TABLE NHAXUATBAN (
	MANXB CHAR(10) PRIMARY KEY,
	TENNXB NVARCHAR(30),
	DIACHI NVARCHAR(30),
	DIENTHOAI VARCHAR(10)
);

-- 6. Bảng SACH (Books)
CREATE TABLE SACH (
	MASACH CHAR(10) PRIMARY KEY,
	TENSACH NVARCHAR(30),
	GIABAN FLOAT,
	MOTA NVARCHAR(30),
	ANHBIA VARCHAR(30),
	NGAYCAPNHAT DATE,
	SOLUONGTON INT,
	MACD CHAR(10),
	MANXB CHAR(10),
	FOREIGN KEY (MACD) REFERENCES CHUDE(MACD),
	FOREIGN KEY (MANXB) REFERENCES NHAXUATBAN(MANXB)
);

-- 7. Bảng CHITIETDONHANG (Order Details)
CREATE TABLE CHITIETDONHANG (
	MADONHANG CHAR(10),
	MASACH CHAR(10),
	SOLUONG INT,
	DONGIA FLOAT,
	CONSTRAINT PK_CTDH PRIMARY KEY (MADONHANG, MASACH),
	CONSTRAINT FK_CTDH_DH FOREIGN KEY (MADONHANG) REFERENCES DONDATHANG(MADONHANG),
	CONSTRAINT FK_CTDH_SACH FOREIGN KEY (MASACH) REFERENCES SACH(MASACH)
);

-- 8. Bảng VIETSACH (Authors of Books)
CREATE TABLE VIETSACH (
	MATG CHAR(10),
	MASACH CHAR(10),
	VAITRO NVARCHAR(30),
	VITRI NVARCHAR(30),
	CONSTRAINT PK_VS PRIMARY KEY (MATG, MASACH),
	CONSTRAINT FK_VS_TG FOREIGN KEY (MATG) REFERENCES TACGIA(MATG),
	CONSTRAINT FK_VS_SACH FOREIGN KEY (MASACH) REFERENCES SACH(MASACH)
);

-- =============================
-- INSERT DATA
-- =============================

-- 1. TACGIA (Authors)
INSERT INTO TACGIA VALUES 
('TG01', N'Nguyễn Nhật Ánh', N'Hồ Chí Minh', '0909123456'),
('TG02', N'Trần Thị Bích Hằng', N'Hà Nội', '0988777666'),
('TG03', N'Lê Hoàng', N'Huế', '0911222333'),
('TG04', N'Nguyễn Ngọc Tú', N'Cà Mau', '0909333444'),
('TG05', N'Phan Hữu Nhiên', N'Đà Nẵng', '0933123123');

-- 2. CHUDE (Book Topics)
INSERT INTO CHUDE VALUES
('CD01', N'Thiếu nhi'),
('CD02', N'Tiểu thuyết'),
('CD03', N'Kinh tế'),
('CD04', N'Kĩ năng sống'),
('CD05', N'Công nghệ thông tin');

-- 3. NHAXUATBAN (Publishers)
INSERT INTO NHAXUATBAN VALUES
('NXB01', N'Kim Đồng', N'Hà Nội', '0241234567'),
('NXB02', N'Trẻ', N'Hồ Chí Minh', '0284567890'),
('NXB03', N'Giáo Dục', N'Đà Nẵng', '0236777888'),
('NXB04', N'Tổng hợp TP.HCM', N'Hồ Chí Minh', '0289999888'),
('NXB05', N'NXB Lao Động', N'Hà Nội', '0245678123');

-- 4. SACH (Books)
INSERT INTO SACH VALUES
('S01', N'Mắt Biếc', 75000, N'Truyện dài', 'matbiec.jpg', '2024-01-01', 100, 'CD02', 'NXB01'),
('S02', N'Tôi thấy hoa vàng trên cỏ xanh', 85000, N'Truyện dài', 'hoavang.jpg', '2024-02-15', 120, 'CD02', 'NXB02'),
('S03', N'Đắc Nhân Tâm', 99000, N'Kỹ năng sống', 'dacnhantam.jpg', '2024-03-10', 200, 'CD04', 'NXB04'),
('S04', N'Nhà giả kim', 115000, N'Tiểu thuyết triết lý', 'nhagiakim.jpg', '2024-05-20', 150, 'CD02', 'NXB02'),
('S05', N'Lập trình C# cơ bản', 150000, N'Sách học lập trình', 'csharp.jpg', '2024-07-12', 80, 'CD05', 'NXB05'),
('S06', N'Thiếu nhi thông minh', 60000, N'Sách cho trẻ em', 'thieunhi.jpg', '2024-04-05', 250, 'CD01', 'NXB01');

-- 5. KHACHHANG (Customers)
INSERT INTO KHACHHANG VALUES
('KH01', N'Lê Minh', 'leminh', '12345', 'leminh@gmail.com', N'Hồ Chí Minh', '0909888777', '2000-05-10'),
('KH02', N'Trần Hòa', 'tranhoa', 'abc123', 'tranhoa@yahoo.com', N'Hà Nội', '0911002200', '1998-11-20'),
('KH03', N'Nguyễn An', 'ngan', 'pass001', 'ngan@gmail.com', N'Đà Nẵng', '0934333222', '2001-01-25'),
('KH04', N'Phạm Phú', 'phuphu', 'mypwd', 'phuphu@gmail.com', N'Cần Thơ', '0977445566', '1999-09-15'),
('KH05', N'Bùi Hương', 'buihuong', 'pw123', 'buihuong@gmail.com', N'Huế', '0902333444', '2003-12-05');

-- 6. DONDATHANG (Orders)
INSERT INTO DONDATHANG VALUES
('DH01', N'Đang giao', '2025-10-10', '2025-10-12', 'KH01'),
('DH02', N'Đã giao', '2025-09-25', '2025-09-28', 'KH02'),
('DH03', N'Chờ xử lý', '2025-10-05', NULL, 'KH03'),
('DH04', N'Đang giao', '2025-10-15', '2025-10-18', 'KH04'),
('DH05', N'Đã giao', '2025-08-30', '2025-09-02', 'KH05');

-- 7. CHITIETDONHANG (Order Details)
INSERT INTO CHITIETDONHANG VALUES
('DH01', 'S01', 2, 75000),   
('DH01', 'S03', 1, 99000),
('DH02', 'S02', 3, 85000),   
('DH03', 'S05', 1, 150000),
('DH04', 'S04', 2, 115000),  
('DH05', 'S06', 4, 60000);

INSERT INTO VIETSACH VALUES
('TG01', 'S01', N'Tác giả chính', N'Trang bìa'),
('TG01', 'S02', N'Tác giả chính', N'Chương 1'),
('TG03', 'S03', N'Người biên soạn', N'Chương 2'),
('TG02', 'S04', N'Dịch giả', N'Lời mở đầu'),
('TG05', 'S05', N'Tác giả', N'Chương 1'),
('TG04', 'S06', N'Tác giả', N'Trang 3');