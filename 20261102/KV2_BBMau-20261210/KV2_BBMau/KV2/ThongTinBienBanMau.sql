


create procedure ThongTinBienBanMau (@p_LoaiVC varchar(20), @p_SoTichKe varchar(50), @p_NgayTichKe varchar(50) ) as
begin
	if @p_LoaiVC ='BO'
		begin
		  select distinct SoTichKe,bb.Client, convert(date, bb.NgayTichKe) as NgayTichKe , bb.MaPhuongTien,bb.MaKhachHang , bb.TenKhachHang , MaHangHoa, TenHangHoa, BeXuat 
			from FPT_tblLenhXuat_HangHoaE5_V  aa, FPT_tblLenhXuatE5_V bb where aa.SoLenh  =bb.SoLenh 	
			  and isnull(bb.Status,'1')  in ('4','5', '31')
				and  not exists (select 1 from [dbo].[tblBienBanMau] cc where bb.SoTichKe =cc.SoTichKe  
						and convert( date,bb.NgayTichKe)  = convert(date, cc.NgayTichKe) )
				  and bb.SoTichKe  = @p_SoTichKe  and   convert(date, bb.NgayTichKe) = @p_NgayTichKe
				  and isnull(bb.MaVanChuyen,'')   ='ZT'
		end 
	else
		begin
		  select distinct SoTichKe,bb.Client, convert(date, bb.NgayTichKe) as NgayTichKe , bb.MaPhuongTien,bb.MaKhachHang , bb.TenKhachHang , MaHangHoa, TenHangHoa, BeXuat 
			from FPT_tblLenhXuat_HangHoaE5_V  aa, FPT_tblLenhXuatE5_V bb where aa.SoLenh  =bb.SoLenh 	
			  and isnull(bb.Status,'1')  in ('4','5', '31')
				and  not exists (select 1 from [dbo].[tblBienBanMau] cc where bb.SoTichKe =cc.SoTichKe  
						and convert( date,bb.NgayTichKe)  = convert(date, cc.NgayTichKe) )
				  and bb.SoTichKe  = @p_SoTichKe  and   convert(date, bb.NgayTichKe) = @p_NgayTichKe
				  and isnull(bb.MaVanChuyen,'')   <> 'ZT'
		end 
end