IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[FNS_FeedManager_ProductLoadAll]') AND type in (N'P', N'PC'))
DROP PROCEDURE [FNS_FeedManager_ProductLoadAll]
GO
IF  EXISTS (SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[Tri_Insert_Product_FeedManager]'))
DROP TRIGGER [Tri_Insert_Product_FeedManager]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[FNS_FeedManager_CopyFromFroogle]') AND type in (N'P', N'PC'))
DROP PROCEDURE [FNS_FeedManager_CopyFromFroogle]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[feedmanager_splitstring_to_table]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [feedmanager_splitstring_to_table]
GO