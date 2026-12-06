use S_MyBase;
--1
select * from Заказы
select * from Клиенты

select Заказы.ID_заказа, Клиенты.Имя
from Заказы inner join Клиенты
on Заказы.ID_клиента = Клиенты.ID_клиента

--2
select Заказы.ID_заказа, Клиенты.Имя
from Заказы inner join Клиенты
on Заказы.ID_клиента = Клиенты.ID_клиента
and Клиенты.Имя like '%Иван%'

--3
select Заказы.ID_заказа, Клиенты.имя,
case
when Заказы.Цена > 10000 then 'Цена больше 10000'
when Заказы.Цена between 8000 and 9000 then 'Цена между 8000 и 9000'
else 'Цена меньше 8000'
end as тип_заказа
from Заказы inner join Клиенты
on Заказы.ID_клиента = Клиенты.ID_клиента

--4
select isnull(Заказы.ID_заказа,'***'), Клиенты.Имя
from Заказы left outer join Клиенты
on Заказы.ID_клиента = Клиенты.ID_клиента

--5
--5
drop table ONE
drop table TWO
create table ONE( id int primary key, valuee nvarchar(20));
insert into ONE(id,valuee)
values(1,'a'),(2,'b'), (3, 'c');

create table TWO( id int primary key, valuee nvarchar(20));
insert into TWO(id,valuee)
values(4,'a'),(5,'e'), (6, 'f');

select ONE.*
from ONE full outer join TWO
on ONE.id = TWO.id
where TWO.id is null;

select TWO. *
from ONE full outer join TWO
on ONE.id = TWO.id
where ONE.id is null;

select *
from ONE full outer join TWO
on ONE.id = TWO.id
where ONE.id is not null or TWO.id is not null;

--6
select Заказы.ID_заказа, Клиенты.Имя
from Заказы cross join Клиенты
where Заказы.ID_клиента = Клиенты.ID_клиента