--1
use UNIVER;
declare @subj char(50),@t char(1000) ='';
declare SUBJ cursor
for select SUBJECT.SUBJECT_NAME from SUBJECT where SUBJECT.PULPIT like 'ИСиТ'

open SUBJ;
fetch SUBJ into @subj;
while @@FETCH_STATUS = 0
	begin
	  set @t = rtrim(@subj) + ',' + @t;
	  fetch SUBJ into @subj;
	end;
print @t;
close SUBJ;





--2
go
declare @subj char(50),@t char(1000) ='';
declare SUBJ cursor local
for select SUBJECT.SUBJECT_NAME from SUBJECT where SUBJECT.PULPIT like 'ИСиТ'

open SUBJ;
fetch SUBJ into @subj;
while @@FETCH_STATUS = 0
	begin
	  set @t = rtrim(@subj) + ',' + @t;
	  fetch SUBJ into @subj;
	end;
print @t;
print '1';
go
declare @subj char(50),@t char(1000) ='';
fetch SUBJ into @subj;
while @@FETCH_STATUS = 0
	begin
	  set @t = rtrim(@subj) + ',' + @t;
	  fetch SUBJ into @subj;
	end;
print '2';
close SUBJ;





go
declare @subj char(50),@t char(1000) ='';
declare SUBJ cursor global
for select SUBJECT.SUBJECT_NAME from SUBJECT where SUBJECT.PULPIT like 'ИСиТ'

open SUBJ;
fetch SUBJ into @subj;
while @@FETCH_STATUS = 0
	begin
	  set @t = rtrim(@subj) + ',' + @t;
	  fetch SUBJ into @subj;
	end;
print @t;
print '1';
go
declare @subj char(50),@t char(1000) ='';
fetch SUBJ into @subj;
while @@FETCH_STATUS = 0
	begin
	  set @t = rtrim(@subj) + ',' + @t;
	  fetch SUBJ into @subj;
	end;
print '2';
close SUBJ;
deallocate SUBJ;





--3
go
declare @subj char(50),@t char(1000) ='';
declare SUBJ cursor local dynamic
for select SUBJECT.SUBJECT_NAME from SUBJECT where SUBJECT.PULPIT like 'ИСиТ'

print   'Количество строк : '+cast(@@CURSOR_ROWS as varchar(5)); 
open SUBJ;
insert SUBJECT(SUBJECT.PULPIT,SUBJECT.SUBJECT,SUBJECT.SUBJECT_NAME)
values('ИСиТ','ssss','sdswsw');
print   'Количество строк : '+cast(@@CURSOR_ROWS as varchar(5)); 
fetch SUBJ into @subj;
while @@FETCH_STATUS = 0
	begin
	  set @t = rtrim(@subj) + ',' + @t;
	  fetch SUBJ into @subj;
	end;
print @t;
print '1';
close SUBJ;






--4
SELECT NAME from STUDENT;

declare @name varchar(50);
declare scrollCursor cursor scroll for
select NAME from STUDENT;
open scrollCursor;

fetch first from scrollCursor into @name;
print 'Первая запись: ' + @name;

fetch last from scrollCursor into @name;
print 'Последняя запись: ' + @name;

fetch next from scrollCursor into @name;
print 'Следующая: ' + @name;

fetch prior from scrollCursor into @name;
print 'Предыдущая запись: ' + @name;

fetch absolute 2 from scrollCursor into @name;
print '2 строка от начала: ' + @name;

fetch relative -9 from scrollCursor into @name;
print '9 строк назад от текущей: ' + @name;
close scrollCursor;
deallocate scrollCursor;





--5
declare @id char(40);
declare curs cursor for
select NAME from STUDENT;
open curs;
fetch next from curs into @id;
update STUDENT set NAME = 'Плешкун Анна Анатольевна' where current of curs;
close curs;
deallocate curs;


select * from STUDENT



--6
declare @studId int;
declare studcur cursor for 
	select p.IDSTUDENT 
	from PROGRESS p
	inner join STUDENT s on p.IDSTUDENT = s.IDSTUDENT
	inner join GROUPS g on s.IDGROUP = g.IDGROUP
	where p.NOTE < 5 
	for update;

open studcur;
fetch next from studcur into @studId;
while @@FETCH_STATUS = 0
begin
    delete from PROGRESS where IDSTUDENT = @studId;
    fetch next from studcur into @studId;
end;

close studcur;
deallocate studcur;

select * from PROGRESS;








declare @studntId int
declare studcur cursor for
select IDSTUDENT from PROGRESS where IDSTUDENT = 1019;

open studcur;
fetch next from studcur into @studntId;
while @@FETCH_STATUS = 0
begin
update PROGRESS set NOTE = NOTE - 1 where IDSTUDENT = @studntId;
fetch next from studcur into @studntId;
end;
close studcur;
deallocate studcur;

select * from PROGRESS