IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[FNS_AmazonConnector_GetOrders]') AND type in (N'P', N'PC'))
DROP PROCEDURE [FNS_AmazonConnector_GetOrders]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [FNS_AmazonConnector_GetOrders]
(
	@AmazonOrderIds	nvarchar(MAX)	--a list of Amazon order IDs (comma-separated list)
)
AS
BEGIN
SET NOCOUNT ON

SET @AmazonOrderIds = isnull(@AmazonOrderIds, '')	
CREATE TABLE #FilteredAmazonOrderIds
(
	AmazonOrderId nvarchar(50) not null
)
INSERT INTO #FilteredAmazonOrderIds (AmazonOrderId)
SELECT distinct ltrim(rtrim(data)) FROM [nop_splitstring_to_table](@AmazonOrderIds, ',')	

CREATE TABLE #AmazonOrderMapIDs (OrderId int, AmazonOrderId nvarchar(30))
--105-7638040-5731416
if (exists(select * from #FilteredAmazonOrderIds))
begin
	insert into #AmazonOrderMapIDs (OrderId, AmazonOrderId)
	select Distinct OI.OrderId, ltrim(rtrim(F.AmazonOrderId)) as AmazonOrderId
		from [OrderNote] OI WITH(NOLOCK), #FilteredAmazonOrderIds F
		where OI.Note collate SQL_Latin1_General_CP1_CI_AS = 'AmazonOrderId='+F.AmazonOrderId collate SQL_Latin1_General_CP1_CI_AS 
end
/*
select O.* 
from [Order] O WITH(NOLOCK)
Where Id in (select Id from #AmazonOrderMapIDs)
	and O.Deleted=0
*/
select * from #AmazonOrderMapIDs

drop table #AmazonOrderMapIDs
drop table #FilteredAmazonOrderIds

END

GO
IF  EXISTS (SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[Tri_Update_Product_AmazonConnector]'))
DROP TRIGGER [Tri_Update_Product_AmazonConnector]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [Tri_Update_Product_AmazonConnector] ON [Product]
FOR UPDATE
AS
if not exists(select S.Value from Setting S WITH (NOLOCK) where S.Name='AmazonSettings.Enabled' and S.Value='True')
begin
	return
end
if not exists(select S.Value from Setting S WITH (NOLOCK) where S.Name='AmazonSettings.UploadPrice' and S.Value='True')
	and not exists(select S.Value from Setting S WITH (NOLOCK) where S.Name='AmazonSettings.UploadStockQuantity' and S.Value='True')
begin
	return
end

if exists(select I.Id from inserted I,deleted D 
	where I.Id=D.Id 
		and (I.Price!=D.Price or I.StockQuantity!=D.StockQuantity))
BEGIN
	insert into FNS_AmazonPriceQuantity (ProductId)
	select I.Id
	from inserted I,deleted D 
	where I.Id=D.Id 
		and (I.Price!=D.Price or I.StockQuantity!=D.StockQuantity)
		and NOT EXISTS (SELECT ProductId FROM FNS_AmazonPriceQuantity A2 WHERE A2.ProductId = I.Id); 
END

GO
