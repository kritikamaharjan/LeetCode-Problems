select e.name, b.bonus from employee e left join bonus b on b.empid = e.empid 
where b.bonus is null OR b.bonus < 1000