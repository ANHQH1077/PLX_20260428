


create PROCEDURE [dbo].[FPT_BienBanMauNum_Thuy]	(@p_Client varchar(5),@p_User varchar(100))
	
AS
BEGIN
	declare @p_Year  nvarchar(10)
	declare @Value nvarchar(20)
	declare @p_Tmp nvarchar(30)
	declare @p_TableID nvarchar(20)
	declare @p_Number int
	declare @ID int
	declare @p_SQL nvarchar(1000)
	   
   set @p_Tmp='00000'
   set @p_Year =CONVERT(nvarchar(10), year(getdate()))
	
   set @p_SQL=' insert into [tblBienBanMauThuyNum] (CrDate,CrUser) values (getdate(),''' + @p_User + '''); SELECT @ID = SCOPE_IDENTITY()'
						 execute sp_executesql @p_sql,N'@Id Numeric OUTPUT',  @ID output		
   set @Value= @p_Client + 'T' + right(@p_Tmp + CAST( @ID as varchar(5))   , 5)    
   select @Value as TableID
END
