--1
use UNIVER;
exec sp_helpindex 'AUDITORIUM'
exec sp_helpindex 'AUDITORIUM_TYPE'
exec sp_helpindex 'PROFESSION'
exec sp_helpindex 'FACULTY'
exec sp_helpindex 'STUDENT'
exec sp_helpindex 'TEACHER'
exec sp_helpindex 'GROUPS'
exec sp_helpindex 'PULPIT'
exec sp_helpindex 'SUBJECT'

create table #TEMP
( 
    TID int, 
    TVAL int,
    TFIELD varchar(100)
);
drop table #TEMP
set nocount on
declare @i int = 0
while @i < 1000
    begin 
    insert #TEMP(TID,TVAL,TFIELD) values (5 * rand(),25 *rand(),replicate('строка',10))
    set @i = @i + 1
    print cast (@i as varchar(5))
    end;

select * from #TEMP
where TID > 1
order by TID desc

checkpoint;
dbcc dropcleanbuffers;

create clustered index #TEMP on #TEMP(TID desc)
drop index #TEMP on #TEMP






--2
go
create table #TEMP2
( 
    TID int, 
    TVAL int,
    TFIELD varchar(100)
);
drop table #TEMP2
set nocount on
declare @i int = 0
while @i < 15000
    begin 
    insert #TEMP2(TID,TVAL,TFIELD) values (5 * rand(),25 *rand(),replicate('строка',10))
    set @i = @i + 1
    print cast (@i as varchar(5))
    end;

select * from #TEMP2
order by tval,tid

select * from #TEMP2
where TID = 1 and TVAl > 3

checkpoint;
dbcc dropcleanbuffers;

create index #IND on #TEMP2(TID,TVAL)
drop index #IND on #TEMP2






--3
go
create table #TEMP3
( 
    TID int, 
    TVAL int,
    TFIELD varchar(100)
);
drop table #TEMP3
set nocount on
declare @i int = 0
while @i < 15000
    begin 
    insert #TEMP3(TID,TVAL,TFIELD) values (5 * rand(),25 *rand(),replicate('строка',10))
    set @i = @i + 1
    print cast (@i as varchar(5))
    end;

checkpoint;
dbcc dropcleanbuffers;

create index #TEMP3 on  #TEMP3(TID) include (TVAL)

select TVAL 
from #TEMP3
where TID > 3

drop index #TEMP3 on #TEMP3





--4
go
create table #TEMP4
( 
    TID int, 
    TVAL int,
    TFIELD varchar(100)
);
drop table #TEMP4
set nocount on
declare @i int = 0
while @i < 20000
    begin 
    insert #TEMP4(TID,TVAL,TFIELD) values (5 * rand(),25 *rand(),replicate('строка',10))
    set @i = @i + 1
    print cast (@i as varchar(5))
    end;
	
checkpoint;
dbcc dropcleanbuffers;



select TID from #TEMP4
where TID = 3

select TID from #TEMP4
where TID > 5

select TID from #TEMP4
where TID >= 2 and TID <= 4

create index #EX on  #TEMP4(TID) where (TID >= 2 and TID <= 4)
drop index #EX on #TEMP4





--5
go
drop table #temp5
create table #temp5
( 
    TID int, 
	TVAL int,
    TFIELD varchar(100)
);

set nocount on;
declare @i int = 0;
while @i < 60000
begin
  insert #TEMP5(TID,TVAL,TFIELD) values (5 * rand(),25 *rand(),replicate('строка',10))
    set @i = @i + 1;
end;

checkpoint;
dbcc dropcleanbuffers;

create index ix_temp5_tid on #temp5(TID);

select name as [Индекс], avg_fragmentation_in_percent as [Фрагментация (%)]
from sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
object_id(N'tempdb..#temp5'), null, null, null) ss 
join sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id
where name is not null;

insert top(50000) #temp5(TID, TVAL,TFIELD)
select TID, TVAL,TFIELD from #temp5;

select name as [Индекс], avg_fragmentation_in_percent as [Фрагментация (%)]
from sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
object_id(N'tempdb..#temp5'), null, null, null) ss 
join sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id
where name is not null;

alter index ix_temp5_tid on #temp5 reorganize;

select name as [Индекс], avg_fragmentation_in_percent as [Фрагментация (%)]
from sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
object_id(N'tempdb..#temp5'), null, null, null) ss 
join sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id
where name is not null;

alter index ix_temp5_tid on #temp5 rebuild with (online = off);

select name as [Индекс], avg_fragmentation_in_percent as [Фрагментация (%)]
from sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
object_id(N'tempdb..#temp5'), null, null, null) ss 
join sys.indexes ii on ss.object_id = ii.object_id and ss.index_id = ii.index_id
where name is not null;

-- 6
drop index ix_temp5_tid on #temp5;
create index ix_temp5_tid on #temp5(TID) with (fillfactor = 65);

select 
    i.name as [Индекс],
    ps.avg_fragmentation_in_percent as [Фрагментация (%)],
    i.fill_factor as [Fill Factor]
from sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
object_id(N'tempdb..#temp5'), null, null, null) ps
join sys.indexes i on ps.object_id = i.object_id and ps.index_id = i.index_id
where i.name is not null;

insert top(5000) #temp5(TID, TVAL, TFIELD)
select TID, TVAL, TFIELD from #temp5;

select 
    i.name as [Индекс],
    ps.avg_fragmentation_in_percent as [Фрагментация (%)],
    i.fill_factor as [Fill Factor]
from sys.dm_db_index_physical_stats(db_id(N'tempdb'), 
object_id(N'tempdb..#temp5'), null, null, null) ps
join sys.indexes i on ps.object_id = i.object_id and ps.index_id = i.index_id
where i.name is not null;

drop table #temp5;