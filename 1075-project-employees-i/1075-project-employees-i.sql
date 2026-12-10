select p.project_id,
round(isnull(sum(experience_years)*1.0/nullif(count(p.project_id),0),0),2) as average_years
from Project p
join Employee e on e.employee_id = p.employee_id
group by p.project_id