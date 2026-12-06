--1 
use UNIVER;
go
create function COUNT_STUDENTS (@faculty varchar(20)) returns int
as
begin
	declare @count int = 0;
	set @count = (
	select count(*) from STUDENT AS STUD
	inner join GROUPS AS GR ON STUD.IDGROUP = GR.IDGROUP
	inner join FACULTY AS FAC ON GR.FACULTY = FAC.FACULTY
	where FAC.FACULTY like @faculty)
	return @count;
end;
go
alter function COUNT_STUDENTS (@faculty varchar(20) = null, @prof varchar(20) = null) returns int
as
begin
	declare @count int = 0;
	set @count = (
	select count(*) from STUDENT AS STUD
	inner join GROUPS AS GR ON STUD.IDGROUP = GR.IDGROUP
	inner join FACULTY AS FAC ON GR.FACULTY = FAC.FACULTY
	inner join PROFESSION AS PROF ON PROF.PROFESSION = GR.PROFESSION
	where FAC.FACULTY like @faculty and PROF.PROFESSION_NAME = @prof)
	return @count;
end;
select * from PROFESSION
declare @f int = dbo.COUNT_STUDENTS('ИТ','Информационные системы и технологии');
print cast(@f as varchar); 
go
--select Наименование_фирмы, dbo.COUNT_STUDENTS('ИТ','23') 
--from Заказчики;
               


--2
go
create FUNCTION FSUBJECTS(@p varchar(20)) returns varchar(300) 
     as
     begin  
     declare @tv char(20);  
     declare @t varchar(300) = 'Дисциплины ';  
     declare cur cursor local static 
     for select SUBJECT.SUBJECT from SUBJECT
	 inner join PULPIT on SUBJECT.PULPIT = PULPIT.PULPIT
	 where PULPIT.PULPIT like @p;
                                                        
     open cur;	  
     fetch  cur into @tv;   	 
     while @@fetch_status = 0                                     
     begin 
         set @t = @t + ', ' + rtrim(@tv);         
         FETCH  cur into @tv; 
     end;
	 close cur;
	 deallocate cur;
     return @t;
     end;  

select PULPIT,dbo.FSUBJECTS(PULPIT) from PULPIT



--3
go
create function FFACPUL(@c varchar(20),@k varchar(20)) returns table
as return
	select * from PROFESSION


select * from dbo.FTovCena(NULL, NULL);
select * from dbo.FTovCena('Стул', NULL);
select * from dbo.FTovCena(NULL, 400);
select * from dbo.FTovCena('Шкаф', 340);



--4
go
alter function FCTEACHER(@c varchar(20)) returns int
as
begin
	declare @countp int = (select count(*) from TEACHER 
	where TEACHER.PULPIT like isnull(@c,TEACHER.PULPIT))
	return @countp;
end;

select PULPIT,dbo.FCTEACHER(PULPIT) [Количество преподавателей]
from PULPIT

select dbo.FCTEACHER(NULL) [Количество преподавателей]
--5