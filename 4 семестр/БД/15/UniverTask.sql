use univer;

create table tr_audit
(
    id int identity, 
    stmt varchar(20) 
    check (stmt in ('ins', 'del', 'upd')),
    trname varchar(50), 
    cc varchar(300)
)
go
alter trigger tr_teacher_ins 
on teacher after insert
as
begin
    declare @a1 varchar(20), @a2 varchar(20), @a3 varchar(20), @a4 varchar(20), @in varchar(300);
    print 'операция вставки';
    
    set @a1 = (select [gender] from inserted);
    set @a2 = (select [teacher] from inserted);
    set @a3 = (select [teacher_name] from inserted);
    set @a4 = (select [pulpit] from inserted);
    set @in = @a1 + ' ' + @a2  + ' ' + @a3 
    + ' ' + @a4;
    
    insert into tr_audit(stmt, trname, cc) 
    values('ins', 'tr_teacher_ins', @in);
    
    return;
end


insert into teacher(teacher, teacher_name, gender, pulpit)
values('ацца', 'сосновец мария игоревна', 'ж', 'исит');

select * from  tr_audit











--2
go
alter trigger tr_teacher_del 
on teacher after delete
as
begin
    declare @a1 varchar(20), @a2 varchar(20), @a3 varchar(20), @a4 varchar(20), @in varchar(300);
    print 'операция удаления';
    
    set @a1 = (select [gender] from inserted);
    set @a2 = (select [teacher] from inserted);
    set @a3 = (select [teacher_name] from inserted);
    set @a4 = (select [pulpit] from inserted);
    set @in = @a1 + ' ' + @a2  + ' ' + @a3 
    + ' ' + @a4;
    
    insert into tr_audit(stmt, trname, cc) 
    values('del', 'tr_teacher_del', @in);
    
    return;
end

delete teacher where teacher like 'ацца';
insert into teacher(teacher, teacher_name, gender, pulpit)
values('ацца', 'сосновец мария игоревна', 'ж', 'исит');

select * from  tr_audit












--3
go
alter trigger tr_teacher_upd
on teacher after update
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @upd varchar(150);
print 'операция изменения'
set @id = (select teacher from inserted)
set @name = (select teacher_name from inserted)
set @gender = (select gender from inserted)
set @pulpit = (select pulpit from inserted)

set @upd = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit

set @id = (select teacher from deleted)
set @name = (select teacher_name from deleted)
set @gender = (select gender from deleted)
set @pulpit = (select pulpit from deleted)

set @upd = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit + ' / ' + @upd

insert into tr_audit(stmt, trname, cc) values ('upd', 'tr_teacher_upd', @upd);
return;
go

update teacher set pulpit = 'поит' where teacher like 'ацца'

select * from tr_audit












--4
go
create trigger tr_teacher
on teacher after insert, delete, update
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @in varchar(300);
declare @ins int = (select count(*) from inserted),
        @del int = (select count(*) from deleted);
if @ins > 0 and @del = 0
begin
    print 'событие: insert'
    set @id = (select teacher from inserted)
    set @name = (select teacher_name from inserted)
    set @gender = (select gender from inserted)
    set @pulpit = (select pulpit from inserted)
    set @in = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit;
    insert into tr_audit(stmt, trname, cc) values ('ins', 'tr_teacher', @in);
end;

else
if @ins = 0 and @del > 0
begin
    print 'событие: delete'
    set @id = (select teacher from deleted)
    set @name = (select teacher_name from deleted)
    set @gender = (select gender from deleted)
    set @pulpit = (select pulpit from deleted)
    set @in = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit;
    insert into tr_audit(stmt, trname, cc) values ('del', 'tr_teacher', @in);
end;
if @ins > 0 and @del > 0
begin
    print 'событие: update'
    set @id = (select teacher from inserted)
    set @name = (select teacher_name from inserted)
    set @gender = (select gender from inserted)
    set @pulpit = (select pulpit from inserted)
    set @in = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit;
    set @id = (select teacher from deleted)
    set @name = (select teacher_name from deleted)
    set @gender = (select gender from deleted)
    set @pulpit = (select pulpit from deleted)
    set @in = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit + ' / ' + @in;
    insert into tr_audit(stmt, trname, cc) values ('upd', 'tr_teacher', @in);
end;
return;
go

insert into teacher(teacher, teacher_name, gender, pulpit) values('сми2', 'сосновец2 мария2 игоревна2', 'ж', 'поит');
update teacher set pulpit = 'поит' where teacher in('сми2');
delete from teacher where teacher in('сми2');

select * from tr_audit

drop trigger tr_teacher











--5
go
create trigger tr_teacher_ins
on teacher after insert
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @ins varchar(100);
print 'операция вставки'
set @id = (select teacher from inserted)
set @name = (select teacher_name from inserted)
set @gender = (select gender from inserted)
set @pulpit = (select pulpit from inserted)

if (@gender not in ('м', 'ж'))
begin
    raiserror('неверно указан пол', 10, 1)
    rollback
end

set @ins = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit
insert into tr_audit(stmt, trname, cc) values ('ins', 'tr_teacher_ins', @ins);
return;
go

insert into teacher(teacher, teacher_name, gender, pulpit) values('сми', 'сосновец мария игоревна', 'жа', 'поит');
select * from tr_audit

drop table tr_audit
drop trigger tr_teacher_ins










--6
go
create trigger tr_teacher_del1 
on teacher  after delete   
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @ins varchar(100);
print 'tr_teacher_del1'
    set @id = (select teacher from deleted)
    set @name = (select teacher_name from deleted)
    set @gender = (select gender from deleted)
    set @pulpit = (select pulpit from deleted)
    set @ins = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit;
    insert into tr_audit(stmt, trname, cc) values ('del', 'tr_teacher_del1', @ins);
go 
create trigger tr_teacher_del2 
on teacher  after delete   
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @ins varchar(100);
print 'tr_teacher_del2'
    set @id = (select teacher from deleted)
    set @name = (select teacher_name from deleted)
    set @gender = (select gender from deleted)
    set @pulpit = (select pulpit from deleted)
    set @ins = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit;
    insert into tr_audit(stmt, trname, cc) values ('del', 'tr_teacher_del2', @ins);
go 
create trigger tr_teacher_del3
on teacher  after delete   
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @ins varchar(100);
print 'tr_teacher_del3'
    set @id = (select teacher from deleted)
    set @name = (select teacher_name from deleted)
    set @gender = (select gender from deleted)
    set @pulpit = (select pulpit from deleted)
    set @ins = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit;
    insert into tr_audit(stmt, trname, cc) values ('del', 'tr_teacher_del3', @ins);
go 

select t.name, e.type_desc 
from sys.triggers  t 
join  sys.trigger_events e  on t.object_id = e.object_id  
where object_name(t.parent_id) = 'teacher' and e.type_desc = 'delete';  

exec  sp_settriggerorder @triggername = 'tr_teacher_del3', 
                            @order = 'first', @stmttype = 'delete';

exec  sp_settriggerorder @triggername = 'tr_teacher_del2', 
                            @order = 'last', @stmttype = 'delete';

insert into teacher values ('тест1', 'тест', 'м', 'исит')
insert into teacher values ('тест2', 'тест', 'м', 'исит')
insert into teacher values ('тест3', 'тест', 'м', 'исит')

delete from teacher where teacher = 'тест1'
delete from teacher where teacher = 'тест2'
delete from teacher where teacher = 'тест3'

select * from tr_audit

drop trigger tr_teacher_del1
drop trigger tr_teacher_del2
drop trigger tr_teacher_del3







--7
use univer
go

create table tr_audit
(
    id int identity,
    stmt varchar(20) check (stmt in('ins', 'del', 'upd')),
    trname varchar(50),
    cc varchar(300)
)
drop table tr_audit

go
alter trigger tr_teacher_ins
on teacher after insert
as 
declare @id varchar(20), @name varchar(50), @gender varchar(1), @pulpit varchar(15), @ins varchar(100);
print 'операция вставки'
set @id = (select teacher from inserted)
set @name = (select teacher_name from inserted)
set @gender = (select gender from inserted)
set @pulpit = (select pulpit from inserted)

if (@gender in ('м'))
begin
    raiserror('дефицит женщин', 10, 1);
    rollback;
end

set @ins = @id + ' ' + @name + ' ' + @gender + ' ' + @pulpit
insert into tr_audit(stmt, trname, cc) values ('ins', 'tr_teacher_ins', @ins);
return;
go

insert into teacher(teacher, teacher_name, gender, pulpit)
values('ИВС', 'иванов иван иванович', 'м', 'исит');

select * from tr_audit

drop trigger tr_teacher_ins









--8
use univer;
go
alter trigger tr_univer_delete
on FACULTY instead of delete
as
    raiserror ('Удаление запрещено', 10, 1);
    return;
go

select * from FACULTY
delete from FACULTY where FACULTY = 'АБС';

drop trigger tr_univer_delete
drop trigger tr_teacher_ins 
drop trigger tr_teacher_del
drop trigger tr_teacher_upd







--9

go
alter trigger DDL_UNIVER on database 
	for DDL_DATABASE_LEVEL_EVENTS  
as  
declare @t varchar(50)= EVENTDATA().value ('(/EVENT_INSTANCE/EventType)[1]', 'varchar(50)');
declare @t1 varchar(50)=EVENTDATA().value ('(/EVENT_INSTANCE/ObjectName)[1]', 'varchar(50)');
declare @t2 varchar(50)=EVENTDATA().value('(/EVENT_INSTANCE/ObjectType)[1]', 'varchar(50)'); 
if @t1 = 'PROFESSION' 
begin
	print 'Тип события: '+@t;
	print 'Имя объекта: '+@t1;
	print 'Тип объекта: '+@t2;
	raiserror( N'операции с таблицами запрещены', 16, 1);  
	rollback;    
end;

alter table PROFESSION drop column PROFESSION_NAME;


disable trigger ddl_univer on database;
drop trigger ddl_univer on database;