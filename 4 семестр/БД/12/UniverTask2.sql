use UNIVER;
set nocount on
if exists (select * from sys.objects    
	            where object_id = object_id(N'DBO.X') )	            
drop table X;           
declare @c int, @flag char = 'c';          
set implicit_transactions on   
create table X(K int );                       
	insert X values (1),(2),(3);
	set @c = (select count(*) from X);
	print 'количество строк в таблице X: ' + cast(@c as varchar(2));
	if @flag = 'r' commit;                  
	else rollback;                               
set implicit_transactions off  
	
if exists (select * from sys.objects     
	           where object_id = object_id(N'DBO.X') )
print 'таблица X есть';  
else print 'таблицы X нет'

go
set nocount on
if exists (select * from sys.objects    
	            where object_id = object_id(N'DBO.X2') )	            
drop table X2;           
declare @c int, @flag char = 'c';          
set implicit_transactions on   
create table X2(K int );                       
	insert X2 values (1),(2),(3),(1),(2),(3);
	set @c = (select count(*) from X2);
	print 'количество строк в таблице X2: ' + cast(@c as varchar(2));
	if @flag = 'c' commit;                  
	else rollback;                               
set implicit_transactions off  
	
if exists (select * from sys.objects     
	           where object_id = object_id(N'DBO.X2') )
print 'таблица X2 есть';  
else print 'таблицы X2 нет'






--2
begin try
begin tran                
insert FACULTY values ('АБС', 'АУКУЦ');
insert FACULTY values ('АСБ', 'АЦЦУЙ');
--delete FACULTY where FACULTY = 'АБС';
--delete FACULTY where FACULTY = 'АСБ';
commit tran;
end try
begin catch
print 'ошибка: '+ case
when error_number() = 2627 and patindex('%FACULTY_PK%', error_message()) > 0 then 'дублирование '	
else 'неизвестная ошибка: '+ cast(error_number() as varchar(5)) + error_message()
end;
if @@trancount > 0 
rollback tran;
end catch;

select * from FACULTY;







--3
declare @point varchar(32);

begin try
begin tran
set @point = 'P1';
save tran @point;
insert STUDENT(IDSTUDENT, NAME, BDAY, INFO, FOTO) values
(20, null, null, null, null),
(20,'ПАУ', null, null, null),
(20,'ВУП', null, null, null),
(20,'ПУП', '1997-08-03', null, null);
set @point = 'P2';
save tran @point;
insert STUDENT(IDSTUDENT, NAME, BDAY, INFO, FOTO) values
(21, 'ОСОБЕННЫЙ СТУДЕНТ', '1997-08-02', null, null);
commit tran;
end try

begin catch
print 'ошибка: '+ case
when error_number() = 2627 and patindex('%STUDENT_PK%', error_message()) > 0 then 'дублирование студента'
else 'неизвестная ошибка: '+ cast(error_number() as varchar(5)) + error_message()
end;
if @@trancount > 0
begin
print 'контрольная точка: '+ @point;
rollback tran @point;
commit tran;
end;
end catch;

select * from STUDENT where IDGROUP = 20;
delete STUDENT where IDGROUP = 20 and IDGROUP = 21;






--4
-- A
set transaction isolation level read uncommitted;
begin transaction;
select 'до вставки', * 
from AUDITORIUM 
where AUDITORIUM = '999-99'; 
------------- t1 ----------
select 'после вставки', * 
from AUDITORIUM 
where AUDITORIUM = '999-99';
commit;
------------ t2 ----------

-- B
begin transaction;
insert into AUDITORIUM (AUDITORIUM, AUDITORIUM_NAME, AUDITORIUM_TYPE, AUDITORIUM_CAPACITY)
values ('999-99', 'Аудитория', 'ЛК', 200);
------------ t1 ----------
------------ t2 ----------
rollback; 

select * from AUDITORIUM

--5
-- A
select * from AUDITORIUM
set transaction isolation level read committed;
begin transaction;
select count(*) as количество 
from AUDITORIUM 
where AUDITORIUM_TYPE = 'ЛК';
------------ t1 ----------
------------ t2 ----------
select 'после обновления' as этап, count(*) as количество 
from AUDITORIUM 
where AUDITORIUM_TYPE = 'ЛК';
commit;

-- B
begin transaction;
------------- t1 ----------
update AUDITORIUM set AUDITORIUM_TYPE = 'ЛК' 
where AUDITORIUM = '121';
commit;
------------- t2 ----------


--6
select * from AUDITORIUM
delete AUDITORIUM where AUDITORIUM = '123-223'
-- A
set transaction isolation level repeatable read;
begin transaction;
select * 
from AUDITORIUM 
where AUDITORIUM = '123-223';
------------ t1 ----------
------------ t2 ----------
select  case
when AUDITORIUM_NAME = 'Аудитория' then 'insert  AUDITORIUM'  else ' ' 
end 'результат', AUDITORIUM_NAME from AUDITORIUM  where AUDITORIUM = '123-223';
commit; 

-- B
begin transaction;
---------- t1---------
insert into AUDITORIUM (AUDITORIUM, AUDITORIUM_NAME, AUDITORIUM_TYPE, AUDITORIUM_CAPACITY)
values ('123-223', 'Аудитория', 'ЛК', 100);
commit;
-- ---------- t2 ----------


--7
-- A
select * from AUDITORIUM
delete AUDITORIUM where AUDITORIUM like '255-7'

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
SELECT * FROM AUDITORIUM WHERE AUDITORIUM_CAPACITY > 50;

------------ t1 ----------
select  * 
from AUDITORIUM 
where AUDITORIUM_CAPACITY > 50;
------------ t2 ----------
commit;

-- B
BEGIN TRANSACTION;
INSERT INTO AUDITORIUM (AUDITORIUM, AUDITORIUM_NAME, AUDITORIUM_TYPE, AUDITORIUM_CAPACITY)
VALUES ('255-8', '255-5', 'ЛК', 100); 
COMMIT;

------------ t1 ----------
commit;
select  * 
from AUDITORIUM 
where AUDITORIUM_CAPACITY > 50;
------------ t2 ----------


--8
begin tran
insert AUDITORIUM_TYPE values ('TEST', 'TEST TEST');
begin tran
update AUDITORIUM set AUDITORIUM = '206-1' where AUDITORIUM_TYPE = 'TEST'
commit
if @@trancount > 0 rollback
select
(select count(*) from AUDITORIUM where AUDITORIUM_TYPE='TEST') 'Количество',
(select count(*) from AUDITORIUM_TYPE where AUDITORIUM_TYPE='TEST') 'Количество'
delete AUDITORIUM_TYPE where AUDITORIUM_TYPE = 'TEST';


