# Database Helper
A seguir está todos os inserts manuais do banco de dados, que serão usados para testes. Os inserts continuarão os mesmos após o deploy, salvo a tabela  ***"Meal"***, que poderá sofrer alterações futuramente

## Profile Types
<ul>
<li>1 - Admin</li>
<li>2 - Cashier</li>
<li>3 - Kitchen</li>
<li>4 - Front Desk</li>
</ul>

Insert para o banco de dados:
```SQL
insert into "ProfileTypes"
("FunctionName")
values
('Admin'), ('Cashier'), ('Kitchen'), ('Front Desk')
```

## Meals

<ul>
<li>1 - Almoço Presencial | Buffet Livre | R$49,90</li>
<li>2 - Almoço Presencial (meia) | Buffet Livre | R$24,95</li>
<li>3 - Marmita Simples | [feijoada] | R$25,00</li>
<li>4 - Marmita Completa | [feijoada, arroz, laranja, torresmo, couve, farofa, vinagrete] | R$39,90</li>
</ul>

Insert para o banco de dados:
```SQL
INSERT INTO "Meals" ("MealName", "Items", "Price") VALUES
('almoço presencial antecipado', ARRAY['buffet livre'], 49.90),
('almoço presencial antecipado (meia)', ARRAY['buffet livre'], 24.95),
('marmita simples', ARRAY['feijoada'], 25.00),
(
    'marmita completa', ARRAY
        [
            'feijoada',
            'arroz',
            'laranja',
            'torresmo',
            'couve',
            'farofa',
            'vinagrete'
        ],
        39.00
);
```