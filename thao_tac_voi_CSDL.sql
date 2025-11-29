use WinForm

select * from SinhVien
select * from Dangnhap
select * from Chitieu
select * from Phong

alter table Phong
add primary key(maphong)

create table Phong
(
	maphong char(3) primary key, 
	trangthai nvarchar(10)
)

create table Chitieu
(
	maphong char(3), 
	sd_after int,
	sd_now int,
	sn_after int,
	sn_now int,
	tiendien float,
	tiennuoc float, 
	trangthaidn nvarchar(10),
	tienphong float,	
	trangthai nvarchar(10)
)



drop table Chitieu

alter table SinhVien 
add constraint fk_SV_MP foreign key (maphong) references Phong(maphong) 
 
alter table Chitieu 
add constraint fk_CT_MP foreign key (maphong) references Phong(maphong) 

insert into Phong
values 
('111', N'Chưa đủ'), 
('222', N'Chưa đủ'), 
('112', N'Chưa đủ'), 
('211', N'Chưa đủ'), 
('317', N'Chưa đủ')


create table Dangnhap
(
	Taikhoan char(8), 
	Matkhau char(3), 
	Chucdanh int
)

drop table Dangnhap


alter table Dangnhap
add constraint FK_DN_SV
foreign key (Taikhoan) references SinhVien(masv)

alter table Dangnhap
add constraint FK_DN_P
foreign key (Matkhau) references Phong(maphong)

select * from Dangnhap

alter Proc SP_DangNhap @tk nvarchar(50) , @mk nvarchar(50) 
as
begin
if (exists (select * from Dangnhap where Taikhoan = @tk and Matkhau = @mk and Chucdanh = 0 ))
	select code = 0  -- la sinh vien
else if (exists (select * from Dangnhap where Taikhoan = @tk and Matkhau = @mk and Chucdanh = 1))
	select code = 1 -- la giao vien
else if (exists (select * from Dangnhap where Taikhoan != @tk and Matkhau = @mk))
	select code = 2 -- la sai ten dang nhap
else if (exists (select * from Dangnhap where Taikhoan = @tk and Matkhau != @mk))
	select code = 3-- la sai mat m khau 
else 
	select code = 4-- tk chua ton tai

end

exec SP_DangNhap 'GV1' , 'Gv1'


create proc sp_ktmaphong @mp char(3)
as
begin	
	if(exists(select * from Phong where maphong = @mp))
		select kt = 1
	else
		select kt = 0
end

exec sp_ktmaphong '111'




create proc ktsl @mp char(3)
as
begin
	if(exists(select * from Phong where maphong = @mp and loaiphong = 10))
	begin
		if((select count(masv) from SinhVien where maphong = @mp) >= 10)
			select kt = 0
		else 
			select kt = 1
	end
	else if(exists(select * from Phong where maphong = @mp and loaiphong = 8))
	begin
		if((select count(masv) from SinhVien where maphong = @mp) >= 8)
			select kt = 2
		else 
			select kt = 3
	end
end

select * from Phong

exec ktsl '111'
select * from SinhVien
select * from Phong


create proc kt_ct @mp char(3)
as
begin
	if(exists(select * from Chitieu where maphong = @mp))
		select kt = 0
	else
		select kt = 1
end

exec kt_ct '112'

select * from Chitieu

select * from Chitieu

create proc tinhtd @mp char(3), @sd int
as
begin
	declare @sodien int = (select sd_after from Chitieu where maphong = @mp)
	if(@sodien >= @sd) 
		select kq = -1
	else
	begin
		declare @dientieuthu int = @sd - @sodien
		if(@dientieuthu <= 50)
			select kq = @dientieuthu * 1901
		else if (@dientieuthu > 50 and @dientieuthu <= 100)
			select kq = (50 * 1901) + (@dientieuthu - 50) * 1965
		else if (@dientieuthu > 100 and @dientieuthu <= 200)
			select kq = (50 * 1901) + (100 * 1965) + (@dientieuthu - 100) * 2281
		else if (@dientieuthu > 200 and @dientieuthu <= 300)
			select kq = (50 * 1901) + (100 * 1965) + (200 * 2281) + (@dientieuthu - 200) * 2873
		else if (@dientieuthu > 300 and @dientieuthu <=400)
			select kq = (50 * 1901) + (100 * 1965) + (200 * 2281) + (300 * 2873) + (@dientieuthu - 300) * 3211
	end
end

exec tinhtd '111', 65

drop proc tinhtd

select * from Chitieu



create proc tinhtn @mp char(3), @sn int
as
begin
	declare @sonuoccu int = (select sn_after from Chitieu where maphong = @mp)
	if(@sonuoccu > @sn)
		select kq = -1
	else
	begin
		declare @nuoctieuthu int = @sn - @sonuoccu
		select kq = @nuoctieuthu * 5000
	end
end

exec tinhtn '111', 20

drop proc tinhtn

exec tinhtp '404'

select * from Phong
select * from Chitieu

create proc tinhtp @mp char(3)
as
begin
	if(exists(select * from Phong where maphong = @mp and loaiphong = 10))
		select kq = 6500000
	else if(exists(select * from Phong where maphong = @mp and loaiphong = 8))
		select kq = 5000000
end



drop proc tinhtp

select * from Phong

exec tinhtp '111'



select * from Dangnhap
select * from Chitieu
select * from SinhVien
select * from Phong

insert into Dangnhap
values
('GV1', 'GV1', 1),
('GV2', 'GV2', 1)


select * from Dangnhap

select * from Phong

insert into Phong
values 
/*('101', N'Chưa đủ', 8, 0), 
('102', N'Chưa đủ', 8, 0),  
('103', N'Chưa đủ', 8, 0),  
('104', N'Chưa đủ', 8, 0),  
('105', N'Chưa đủ', 8, 0),  
('106', N'Chưa đủ', 8, 0),  
('107', N'Chưa đủ', 8, 0), 
('108', N'Chưa đủ', 8, 0),  
('109', N'Chưa đủ', 8, 0),  
('110', N'Chưa đủ', 8, 0),  
('111', N'Chưa đủ', 10, 0),  
('112', N'Chưa đủ', 8, 0),  
('113', N'Chưa đủ', 8, 0), 
('114', N'Chưa đủ', 8, 0),  
('115', N'Chưa đủ', 8, 0),  
('116', N'Chưa đủ', 8, 0),  
('117', N'Chưa đủ', 8, 0)*/
('201', N'Chưa đủ', 8, 0), 
('202', N'Chưa đủ', 8, 0),  
('203', N'Chưa đủ', 8, 0),  
('204', N'Chưa đủ', 8, 0),  
('205', N'Chưa đủ', 8, 0),  
('206', N'Chưa đủ', 8, 0),  
('207', N'Chưa đủ', 8, 0), 
('208', N'Chưa đủ', 8, 0),  
('209', N'Chưa đủ', 8, 0),  
('210', N'Chưa đủ', 8, 0),  
('211', N'Chưa đủ', 10, 0),  
('212', N'Chưa đủ', 8, 0),  
('213', N'Chưa đủ', 8, 0), 
('214', N'Chưa đủ', 8, 0),  
('215', N'Chưa đủ', 8, 0),  
('216', N'Chưa đủ', 8, 0),  
('217', N'Chưa đủ', 8, 0), 
('301', N'Chưa đủ', 8, 0), 
('302', N'Chưa đủ', 8, 0),  
('303', N'Chưa đủ', 8, 0),  
('304', N'Chưa đủ', 8, 0),  
('305', N'Chưa đủ', 8, 0),  
('306', N'Chưa đủ', 8, 0),  
('307', N'Chưa đủ', 8, 0), 
('308', N'Chưa đủ', 8, 0),  
('309', N'Chưa đủ', 8, 0),  
('310', N'Chưa đủ', 8, 0),  
('311', N'Chưa đủ', 10, 0),  
('312', N'Chưa đủ', 8, 0),  
('313', N'Chưa đủ', 8, 0), 
('314', N'Chưa đủ', 8, 0),  
('315', N'Chưa đủ', 8, 0),  
('316', N'Chưa đủ', 8, 0),  
('317', N'Chưa đủ', 8, 0), 
('401', N'Chưa đủ', 8, 0), 
('402', N'Chưa đủ', 8, 0),  
('403', N'Chưa đủ', 8, 0),  
('404', N'Chưa đủ', 8, 0),  
('405', N'Chưa đủ', 8, 0),  
('406', N'Chưa đủ', 8, 0),  
('407', N'Chưa đủ', 8, 0), 
('408', N'Chưa đủ', 8, 0),  
('409', N'Chưa đủ', 8, 0),  
('410', N'Chưa đủ', 8, 0),  
('411', N'Chưa đủ', 10, 0),  
('412', N'Chưa đủ', 8, 0),  
('413', N'Chưa đủ', 8, 0), 
('414', N'Chưa đủ', 8, 0),  
('415', N'Chưa đủ', 8, 0),  
('416', N'Chưa đủ', 8, 0),  
('417', N'Chưa đủ', 8, 0), 
('501', N'Chưa đủ', 8, 0), 
('502', N'Chưa đủ', 8, 0),  
('503', N'Chưa đủ', 8, 0),  
('504', N'Chưa đủ', 8, 0),  
('505', N'Chưa đủ', 8, 0),  
('506', N'Chưa đủ', 8, 0),  
('507', N'Chưa đủ', 8, 0), 
('508', N'Chưa đủ', 8, 0),  
('509', N'Chưa đủ', 8, 0),  
('510', N'Chưa đủ', 8, 0),  
('511', N'Chưa đủ', 10, 0),  
('512', N'Chưa đủ', 8, 0),  
('513', N'Chưa đủ', 8, 0), 
('514', N'Chưa đủ', 8, 0),  
('515', N'Chưa đủ', 8, 0),  
('516', N'Chưa đủ', 8, 0),  
('517', N'Chưa đủ', 8, 0)


use WInForm

select * from Chitieu
select * from SinhVien
select * from Phong
select * from Dangnhap


insert into Chitieu
values
('101', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('102', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('103', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('104', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('105', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('106', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('107', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('108', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('109', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('110', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('111', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('112', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('113', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('114', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('115', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('116', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('117', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'), 
('201', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('202', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('203', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('204', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('205', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('206', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('207', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('208', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('209', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('210', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('211', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('212', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('213', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('214', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('215', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('216', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('217', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'), 
('301', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('302', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('303', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('304', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('305', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('306', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('307', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('308', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('309', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('310', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('311', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('312', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('313', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('314', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('315', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('316', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('317', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'), 
('401', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('402', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('403', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('404', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('405', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('406', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('407', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('408', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('409', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('410', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('411', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('412', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('413', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('414', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('415', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('416', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('417', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('501', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('502', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('503', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('504', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('505', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('506', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('507', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('508', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('509', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 6500000, N'Chưa nộp'),
('510', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('511', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('512', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('513', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('514', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('515', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('516', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp'),
('517', 0, 0, 0, 0, 0, 0, N'Chưa nộp', 5000000, N'Chưa nộp')





select * from Phong

select p.maphong, p.trangthai, sv.tensv, sv.masv, sv.cccd, sv.gioitinh, sv.diachi 
from SinhVien sv inner join Phong p on sv.maphong = p.maphong

update SinhVien
set gioitinh = N'Nữ'
where maphong = '201'

select * from Chitieu
update Chitieu
set trangthaidn = N'Chưa nộp' , trangthai = N'Chưa nộp'
where maphong = '111'


create proc Sodientruoc @mp char(3)
as
begin
	
		select sd_now from Chitieu where maphong = @mp
end

exec Sodientruoc '111'

drop proc Sodientruoc



create proc Sonuoctruoc @mp char(3)
as
begin
	
		select sn_now from Chitieu where maphong = @mp
end
	
exec Sonuoctruoc '111'

drop proc Sonuoctruoc


select * from Chitieu





create proc sodiencu @mp char(3)
as
begin
	select sd_after from Chitieu where maphong = @mp
end

create proc sonuoccu @mp char(3)
as
begin
	select sn_after from Chitieu where maphong = @mp
end

exec Thanhtiendien '111'
select * from Chitieu where trangthaidn = N'Đã nộp'

create proc Thanhtiendien @mp nvarchar(10)
as
begin
	select tiendien from Chitieu where maphong = @mp and trangthaidn = N'Đã nộp'
end

drop proc Thanhtiendien




create proc Thanhtiennuoc @mp char(3)
as
begin
	select tiennuoc from Chitieu where maphong = @mp and trangthaidn = N'Đã nộp'
end





update Chitieu
set trangthaidn = N'Chưa nộp'
where maphong = '111'
select * from Chitieu

alter table Chitieu 
alter column tiennuoc int












