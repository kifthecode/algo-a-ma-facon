-- Q1 – Afficher le nom, la date d’embauche de tous les employés qui travaillent dans le même département que BLAKE (en excluant BLAKE).

select ename, hiredate
from emp 
where deptno = (select deptno from emp where ename = 'BLAKE') and ename <> 'BLAKE';


-- Q2 – Afficher le numéro et le nom de tous les employés qui ont un salaire supérieur à la moyenne. Trier les résultats par ordre de salaire décroissant

select empno, ename 
from emp 
where sal > ( select  avg(sal) from emp  ) order by sal desc ;


-- Q3 – Ecrire une requête qui affichera le numéro et le nom de tous les employés qui travaillent avec une personne dont le nom contient un T (dans le même département).

select empno, ename
from emp
where ename  in (select empno   from emp where ename like '%T%' );

-- Q4 – Afficher le nom, le numéro de département, le poste de tous les employés dont la localisation du département est DALLAS.

select ename, deptno, job
from emp 
where deptno in (select deptno from dept where loc = 'DALLAS');

-- Q5 – Afficher le nom et le salaire de tous les employés dont KING est directement responsable.

select ename, sal
from empl
where mgr = (select empno from emp where name = 'KING');


-- Q6 – Afficher le numéro de département, le nom et le poste de tous les employés du département ventes : SALES.

select deptno, ename, job
from emp 
where depno = (select deptno from dept where name = 'SALES');

-- Q7 – Modifier le requête de la question 3 pour afficher le numéro, le nom, le salaire de tous les employés dont le salaire est supérieur à la moyenne et qui travaillent avec une personne dont le nom contient un T.

select empno, ename, sal
from emp
where sal > (select avg (sal) from emp) and deptno in (select deptno from emp where ename like '%T%');


-- Q8 – Déterminez le nombre de personnes ayant des subordonnés, sans en donner la liste. 
   --Contrainte : ne pas utiliser l'option DISTINCT dans la fonction COUNT.

   select count(*)  nb_managers
   from emp 
   where empno in (select mgr from emp); 