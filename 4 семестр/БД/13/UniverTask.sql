--1-2
use UNIVER;
create procedure PSUBJECT
as
begin
	declare @c int = (select count(*) from SUBJECT)
	select SUBJECT[код],SUBJECT_NAME[дисциплина],PULPIT[кафедра]from SUBJECT
	return @c;
end;

declare @k int = 0, @r int = 0;
exec @k = PSUBJECT @p = 'ИСиТ', @c = @r output;
print 'Количество строк = ' + cast(@r as varchar(10));






--3
go
create table #SUBJECT(
	код char(10) primary key,
	дисциплина varchar(100),
	кафедра char(20)
)

ALTER procedure PSUBJECT @p varchar(20)= null
as
begin
	declare @k int = (select count(*) from SUBJECT)
	select SUBJECT[код],SUBJECT_NAME[дисциплина],PULPIT[кафедра]from SUBJECT
	where PULPIT like @p
	return @k;
end;

insert #SUBJECT exec PSUBJECT @p = 'ИСиТ';

select * from #SUBJECT



--4
create procedure PAUDITORIUM_INSERT @a char(20), @n varchar(50), @c int, @t char(20)
as
begin
	begin try
		insert into AUDITORIUM values(@a,@n,@c,@t);
		return 1;
	end try
	begin catch
		print ERROR_NUMBER()
		print ERROR_MESSAGE()
		print ERROR_LINE()
		print ERROR_PROCEDURE()
		print ERROR_SEVERITY()
		print ERROR_STATE()
		return -1;
	end catch;
end;

declare @rc int;
exec @rc =  PAUDITORIUM_INSERT @a = '23',@n = '123',  @c = 23, @t = '23'
print 'Код ошибки = ' + cast(@rc as varchar); 
--5
go
alter procedure SUBJECT_REPORT @p char(10)
as 
begin
	declare @rc int = 0;
	begin try
		declare cur cursor for select SUBJECT.SUBJECT_NAME from SUBJECT where PULPIT like @p
		if not exists (select SUBJECT.SUBJECT_NAME from SUBJECT where PULPIT like @p)
			raiserror('ошибка',11,1);
		else
			declare @c varchar(50);
			declare @t varchar(600) = '';
			open cur;
			fetch cur into @c;
			while @@FETCH_STATUS = 0
			  begin
			    set @t = rtrim(@c) + ',' + @t;
				set @rc = @rc + 1;
				fetch cur into @c;
			  end;
			print @t;
			deallocate cur;
			close cur;

		return @rc;
	end try
	begin catch
		print 'ошибка в параметрах'
		return @rc;
	end catch;
	
end;

declare @co int;
exec @co = SUBJECT_REPORT @p = 'ИСиТ'
print cast(@co as varchar);

--6
DROP PROCEDURE IF EXISTS PAUDITORIUM_INSERTX 
GO
CREATE PROCEDURE PAUDITORIUM_INSERTX @a NVARCHAR(20), @n NVARCHAR(50), @c INT = 0, @t NVARCHAR(10), @tn NVARCHAR(50)
AS
BEGIN
DECLARE @rc INT = 1;
BEGIN TRY
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRAN
INSERT INTO AUDITORIUM_TYPE(AUDITORIUM_TYPE, AUDITORIUM_TYPENAME) VALUES(@t, @tn)
EXEC @rc = PAUDITORIUM_INSERT @a, @n, @c, @t;
COMMIT TRAN;
RETURN @rc;
END TRY
BEGIN CATCH	
PRINT 'ERROR NUMBER: ' + CAST(ERROR_NUMBER() AS VARCHAR(6));
PRINT 'ERROR MESSAGE: ' + ERROR_MESSAGE();
PRINT 'ERROR SEVERITY: ' + CAST(ERROR_SEVERITY() AS VARCHAR(6));
PRINT 'ERROR STATE: ' + CAST(ERROR_STATE() AS VARCHAR(8));
PRINT 'ERROR LINE: ' + CAST(ERROR_LINE() AS VARCHAR(8));
IF ERROR_PROCEDURE() IS NOT NULL
PRINT 'NAME OF PROCEDURE: ' + ERROR_PROCEDURE();
IF @@TRANCOUNT > 0 ROLLBACK TRAN;
RETURN -1;
END CATCH;

DECLARE @result INT;
EXEC @result = PAUDITORIUM_INSERTX @a='324-1', @n='ЛК-К', @c=50,@tn='Комп. класс', @t='РщОСТО';
SELECT * FROM AUDITORIUM
SELECT * FROM AUDITORIUM_TYPE;