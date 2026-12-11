# Dicionario de Dados
Esse documento fala sobre a estrutura do banco de dados, por que cada campo e o que cada campo significa.

## Schema
Schema do banco de dados completo aqui

## Tabelas

### Tabelas Padrão

#### Buyers
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | bigint | Identificador | Não | Sim |
| Name | text | Nome do comprador | Sim | Não |
| Phone | text | telefone do comprador/comprador pai | Sim | Não |
| EmployeeId | bigint | Identificador do voluntario responsavel pela venda | Não | Não |
| LeadBuyerId | bigint | Identificador do comprador pai | Sim | Não |

#### Employees
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | bigint | Identificador | Não | Sim |
| Name | text | Nome do voluntário | Sim | Não |
| Phone | text | Telefone do voluntário | Sim | Não |
| Cpf | text | Cpf do voluntário | Sim | Não |
| PasswordHash | text | hash de senha do voluntario | Sim | Não |
| RegisterDate | DateTime | data de registro do voluntario | Não | Não |
| ProfileTypeId | integer | Tipo do perfil do usuário | Não | Não |

#### Tickets
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | bigint | Identificador | Não | Sim |
| BuyDate | DateTime | data da compra | Não | Não |
| Cleared | boolean | já foi utilizado ou não | Não | Não |
| ClearedDate | DateTime | data e hora em que foi utilizado | Sim | Não |
| MealId | integer | Identificador do tipo de marmita | Não | Não |
| BuyerId | bigint | Identificador do dono do ingresso | Não | Não |

#### Meals
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | integer | Identificador | Não | Sim |
| MealName | text | Nome do tipo de marmita | Sim | Não |
| Items | text[] | Itens que vão na marmita | Sim | Não |
| Price | numeric | preço unitario | Não | Não |

#### ProfileTypes
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | integer | Identificador | Não | Sim |
| FunctionName | text | nome da função | Sim | Não |

#### RefreshTokens
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | integer | Identificador | Não | Sim |
| Token | text | token | Sim | Não |
| EmployeeId | bigint | Identificador do voluntario | Não | Não |
| CreatedDate | DateTime | Data de criação do token | Não | Não |
| ExpiresAt | DateTime | Data em que expira o token | Não | Não |

#### Products
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | bigint | Identificador | Não | Sim |
| Name | Varchar | Nome do produto | Não | Não |
| Category | Varchar[] | Array com as categorias dos produtos | Sim | Não |
| unitType | Varchar | como o produto é contado fisicamente (pacote, fardo, prato) | Não | Não |
| unitExibe | Varchar | como o usuário vai ver (KG, UN, L, ml) | Não | Não |
| conversionFactor | float | quanto vale 1 unidade fisica | Não |  Não |
| quantity | float | quantidade disponivel no estoque | Não | Não |
| saleValue | float | valor de venda | Não | Não |

#### Donation
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| Id | bigint | Identificador | Não | Sim |
| productId | bigint | Identificador do produto | Não | Não |
| donationDate | DateTime | Data em que foi realizada a doação/compra | Não | Não |
| buyValue | float | Valor da compra (R$00.00 para doações) | Não | Não | 

### Tabelas de Log

#### ProductMoves
| Campo | Tipos | Descrição | Nulo | PK |
|---|---|---|---|---|
| id | bigint | Identificador | Não | Sim |
| employeeId | bigint | Identificador do voluntário | Não | Não |
| productId | bigint | Identificador do produto | Não | Não |
| date | DateTime | Data e Hora do ocorrido | Não | Não |
| action | varchar | ação realizada (nome da função no código) | Não | Não |
#### TicketMoves