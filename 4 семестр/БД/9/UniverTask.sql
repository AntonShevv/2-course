-- 1
use UNIVER;
declare @a int = 132321;
declare @b smallint = 232;
declare @c tinyint;
declare @d numeric(12,5);
declare @e char(10);
declare @f varchar(10);
declare @g datetime = getdate();
declare @h time = getdate();

select @e = '23';
select @f = '23ewq';
set @a = 3;
set @b = 23;
set @c = 13;
set @d = 33;

select @a a;
select @b b;
select @c c;
select @d d;
print 'e ' + cast(@e as varchar);
print 'f ' + cast(@f as varchar);
print 'g  ' + cast(@g as varchar);
print 'h  ' + cast(@h as varchar);








--2
declare @ОбщаяВместимость numeric(8, 3) = (select cast(sum(AUDITORIUM.AUDITORIUM_CAPACITY) as numeric(8,3)) from AUDITORIUM), 
        @КоличествоАудиторий real, 
        @СредняяВместимость numeric(8, 3), 
        @ВместимостьМеньшеСредней real,
        @ПроцентАудиторий real

if @ОбщаяВместимость > 200
begin
	select @КоличествоАудиторий = (select cast(count(*) as numeric(8, 3)) from AUDITORIUM),
		   @СредняяВместимость = (select cast(avg(AUDITORIUM.AUDITORIUM_CAPACITY) as numeric(8,3)) from AUDITORIUM)
    
	set @ВместимостьМеньшеСредней = (select cast(count(*) as numeric(8, 3)) from AUDITORIUM
               where AUDITORIUM.AUDITORIUM_CAPACITY < @СредняяВместимость)
	set @ПроцентАудиторий = (@ВместимостьМеньшеСредней * 100) / @КоличествоАудиторий;
    
	select @ОбщаяВместимость as 'Общая вместимость аудиторий', 
           @КоличествоАудиторий as 'Количество аудиторий', 
           @СредняяВместимость as 'Средняя вместимость',
           @ВместимостьМеньшеСредней as 'Количество аудиторий, вместимость которых меньше средней',
           @ПроцентАудиторий as 'Процент аудиторий'
end
else 
	print 'Общая вместимость аудиторий = ' + @ОбщаяВместимость;










--3
print @@ROWCOUNT;
print @@VERSION;
print @@SPID;
print @@ERROR;
print @@SERVERNAME;
print @@TRANCOUNT;
print @@FETCH_STATUS;
print @@NESTLEVEL;









--4
--4.1
declare @t float = 0.4, 
        @x float = 0.3,
        @z real;

if (@t > @x) 
    set @z = power(sin(@t), 2);
else if (@t < @x)
    set @z = 4 * (@t + @x);
else
    set @z = 1 - exp(@x - 2);

print 'результат z = ' + cast(@z as varchar(20));
     


--4.2
declare @ФИО varchar(100) = 'Макейчик Татьяна Леонидовна'
print 'ФИО ' + @ФИО

declare @НовоеФИО varchar(100) = substring(@ФИО, 0, charindex(' ', @ФИО) + 1) 
+ substring(@ФИО, charindex(' ', @ФИО) + 1, 1) + '. '
+ substring(@ФИО, charindex(' ', @ФИО, charindex(' ', @ФИО) + 1) + 1, 1) + '.'
print 'Новое ФИО ' + @НовоеФИО



--4.3
select NAME, BDAY, 2025-year(BDAY) [Возвраст]	
from STUDENT 
where month(bday) = month(getdate()) + 1



--4.4
select * from PROGRESS


select *
from (select *,
(case
when datepart(weekday, PROGRESS.pdate) = 1 then 'понедельник'
when datepart(weekday, PROGRESS.pdate) = 2 then 'вторник'
when datepart(weekday, PROGRESS.pdate) = 3 then 'среда'
when datepart(weekday, PROGRESS.pdate) = 4 then 'четверг'
when datepart(weekday, PROGRESS.pdate) = 5 then 'пятница'
when datepart(weekday, PROGRESS.pdate) = 6 then 'суббота'
when datepart(weekday, PROGRESS.pdate) = 7 then 'воскресенье'
end) день_недели
from PROGRESS
where PROGRESS.SUBJECT like '%бд%') as tr;







--5
use S_MyBase;
declare @КоличествоТоваров int = (select count(*) from Товары);

if @КоличествоТоваров > 2
begin
    print 'Количество товаров больше 2';
    print 'Текущее количество товаров = ' + cast(@КоличествоТоваров as varchar(10));
end
else
begin
    print 'Количество товаров меньше или равно 2';
    print 'Текущее количество товаров = ' + cast(@КоличествоТоваров as varchar(10));
end








--6
select *
from (
select 
case 
    when note between 1 and 3 then 'плохо'
    when note between 4 and 7 then 'хорошо'
    when note between 8 and 10 then 'отлично'
else 'err'
end as [оценки], 
count(*) as [количество]
from PROGRESS, FACULTY
where FACULTY.FACULTY = 'ИТ'
group by 
case 
     when note between 1 and 3 then 'плохо'
     when note between 4 and 7 then 'хорошо'
     when note between 8 and 10 then 'отлично'
else 'err'
end
) as t







--7
create table #TEMP
( 
    TID int, 
    TVAL int,
    TFIELD varchar(100)
);
drop table #TEMP
set nocount on
declare @i int = 0
while @i < 10
    begin 
    insert #TEMP(TID,TVAL,TFIELD) values (5 * rand(),25 *rand(),replicate('строка',10))
    set @i = @i + 1
    print cast (@i as varchar(5))
    end;
select * from #TEMP









--8
declare @число int = 1  
print @число/1   
return  
print @число/0 








--9
go
begin try
declare @число int
set @число = 1 /0
end try
begin catch
print ERROR_NUMBER()
print ERROR_MESSAGE()
print ERROR_LINE()
print ERROR_PROCEDURE()
print ERROR_SEVERITY()
print ERROR_STATE()
end catch