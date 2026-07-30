# Especificações do Projeto

## Personas
Para facilitar o entendimento do problema, mapeamos as seguintes personas:

| Imagem   | Nome | Descrição |
|------------------|-----------|------------------|
| ![João Carlos](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t3-compartilhar/blob/b887dc18c724a4a7c7215b53c449038389307fe0/documentos/img/Doador.jpeg) | João Carlos (Doador) | João Carlos tem 32 anos, é dono de uma distribuidora de alimentos e mora sozinho. Ele está sempre procurando formas de contribuir com a comunidade, mas não possui um canal centralizado para organizar suas doações. João Carlos deseja doar alimentos, como arroz, feijão e outros produtos, de forma simples e segura.  Ele procura uma plataforma que facilite esse processo, permitindo que ele saiba quanto, quando e para quem doar, garantindo que suas doações cheguem às pessoas que realmente precisam. |
| <img src="https://github.com/user-attachments/assets/81e985a8-5e12-4416-80f6-ce32f12cc861" height=400 width=300/><br>  | Marcelo Flores (Doador) | Marcelo é dono de uma loja de roupas em seu bairro. Ele possui algumas peças da última coleção que não foram vendidas e deseja doá-las para pessoas em situação de vulnerabilidade social. Busca uma plataforma simples que permita cadastrar suas doações, acompanhar o que foi retirado e ter mais clareza sobre o impacto da sua contribuição. |
| ![Publico](https://github.com/user-attachments/assets/bab57e75-e4dd-4653-96e1-833102440f48) | Carlos Almeida (Doador) | Carlos tem 50 anos, é proprietário de um pequeno supermercado e, apesar de já ter clientes fiéis, percebe que alguns produtos próximos do vencimento ou sobras de estoque poderiam ser destinados a quem precisa. Ele deseja contribuir com a comunidade doando alimentos e itens básicos, mas sente dificuldade em organizar essas doações de forma eficiente. Busca uma plataforma prática que permita cadastrar suas doações, acompanhar a retirada pelos beneficiários e entender o impacto de suas ações sem complicações burocráticas.|
| ![Persona 2](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t3-compartilhar/blob/b887dc18c724a4a7c7215b53c449038389307fe0/documentos/img/Pessoa-necessitada.jpeg) | Roberto Silva (Pessoa necessitada) | Roberto Silva tem 42 anos, está desempregado e mora em uma região periférica. Ele enfrenta dificuldades financeiras que comprometem diretamente sua alimentação e depende da solidariedade de outras pessoas para conseguir viver com dignidade. Com poucos recursos e sem renda fixa, Roberto deseja uma forma simples e sem burocracia de receber ajuda, garantindo que ele possa receber as doações e que elas estejam alinhadas a sua necessidade.|
| ![Persona 2](https://github.com/user-attachments/assets/d285aee3-3beb-4224-a943-0325d32ca217) | Neuza Oliveira (Pessoa necessitada) | Neuza Silva tem 47 anos, é mãe solteira de três filhos e vive em situação com pouco recurso financeiro, morando de favor na casa de uma tia. Sustenta a família com trabalhos temporários como diarista e depende de doações para garantir o alimento de casa. Apesar das dificuldades, Neuza possui o benefício do Governo o Bolsa Família no valor aproximado de R$ 800,00, mas infelizmente não é o suficiente para toda a família.|
| ![Professora](https://github.com/user-attachments/assets/dc7075c8-5d7a-4286-8116-21c67556dbd7) | Ana Martins (Pessoa necessitada) | Ana tem 45 anos, trabalha em uma fábrica e recebe um salário mínimo, mas precisa cuidar das despesas da casa e dos pais idosos, comprando remédios e garantindo o básico do dia a dia. Seu salário não é suficiente para cobrir todas as necessidades da família, e ela frequentemente precisa racionar alimentos. Ana busca uma forma confiável e simples de receber doações de alimentos e roupas, para garantir a dignidade da sua família e reduzir o estresse causado pela escassez.|

 
## Histórias de Usuários
| EU COMO...  | QUERO / PRECISO                                                                              | PARA...                                                                  |
|------------------|------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------|
| Doador | Quero cadastrar minhas doações no sistema. | Contribuir de forma simples com roupas ou alimentos não perecíveis.       |
| Doador | Quero visualizar o histórico das minhas doações. | Acompanhar meu engajamento social. |
| Doador | Quero realizar doações em maior volume. | Ampliar o alcance das doações com eficiência e previsibilidade.  |                
| Doador | Quero acessar métricas e relatórios de doações. | Acompanhar o impacto social da minha empresa.
| Pessoa necessitada | Quero cadastrar minhas necessidades na plataforma e receber doações de forma simples. | Obter apoio com alimentos e roupas, garantindo dignidade no dia a dia. |
| Pessoa necessitada |  Quero visualizar as doações disponíveis em minha cidade. | Encontrar mais facilmente doações que atendam as minhas necessidades. |
| Pessoa necessitada | Quero visualizar meu historico de doações retiradas e separadas. | Ter controle e organização sobre as doações. |
| Pessoa necessitada | Quero agendar a retirada das doações. | Planejar melhor meu dia e evitar deslocamentos desnecessários. |

## Requisitos

As tabelas que se seguem apresentam os requisitos funcionais e não funcionais que detalham o escopo do projeto. Para determinar a prioridade de requisitos, aplicar uma técnica de priorização de requisitos e detalhar como a técnica foi aplicada.

Para mais informações, consulte os microfundamentos Fundamentos de Engenharia de Software e Engenharia de Requisitos de Software. 

### Requisitos Funcionais

|ID    | Descrição do Requisito  | Prioridade |
|------|-----------------------------------------|----|
|RF-001| Exibir a landing page inicial do sistema com informações sobre a plataforma, destacando botões de acesso para doadores e receptores, além de seções explicando como funciona o processo de doação. | MÉDIA |
|RF-002| Permitir que doadores e receptores façam login no sistema e sejam direcionados ao painel correspondente ao seu perfil. O login deve oferecer cadastro, login e recuperação de senha | ALTA | 
|RF-003| Enviar notificações por e-mail aos usuários em dois casos: (1) e-mail de boas-vindas ao concluir o cadastro, e (2) e-mail de recuperação de senha quando solicitado. | ALTA |
|RF-004| Permitir que o doador cadastre/publique uma doação informando título, descrição, itens, data de vencimento, janela de retirada, quantidade e categoria  | ALTA |
|RF-005| Permitir que o doador visualize a lista de suas doações classificadas por status (Ativas, Reservadas, Retiradas, Canceladas, Expiradas)   | ALTA |
|RF-006| Permitir que o doador acesse um dashboard com métricas de suas doações (percentual doado, ranking de estabelecimentos e posição do seu estabelecimento)  | MÉDIA |
|RF-007| Permitir que o receptor visualize todas as doações disponíveis na sua cidade e possa filtrar as doações por categoria (ex:. Alimentos, vestuário…)  | ALTA |
|RF-008| Permitir que o receptor agende a retirada de uma doação no ponto de coleta da sua cidade gerando uma reserva de coleta | MÉDIA |
|RF-009| Permitir que o receptor visualize o histórico de retiradas, classificadas em “Próximas retiradas” e “Retiradas finalizadas”   | MÉDIA |
|RF-010| Permitir que o receptor e doador edite seus dados cadastrais e faça logout na plataforma | MÉDIA |
|RF-011| Permitir que o receptor gere o código de confirmação a ser informado no momento da retirada com o doador e assim finalizar o processo de doação | BAIXA |
|RF-012| Bloquear novos agendamentos de retirada quando o usuário atingir o limite configurado (ex.: 3 reservas por semana)   | MÉDIA |
|RF-013| Alterar automaticamente o status de uma doação para “EXPIRADA” quando a data de vencimento for atingida   | MÉDIA |
|RF-014| Permitir que receptores visualizem e avaliem os doadores e que os doadores visualizem o histórico de avaliações do estabelecimento | MÉDIA |

### Requisitos não Funcionais

|ID     | Descrição do Requisito  |Prioridade |
|-------|-------------------------|----|
|RNF-001| A aplicação deve estar disponível 24 horas por dia, 7 dias por semana | ALTA | 
|RNF-002| A aplicação deve ser compatível com os principais navegadores (Chrome, Firefox e Edge)|  ALTA | 
|RNF-003| A aplicação deve utilizar o Microsoft SQL Server para armazenamento de dados |  ALTA | 
|RNF-004| O sistema deve ser responsivo para rodar em um dispositivos móvel |  MÉDIA | 
|RNF-005| Para que qualquer usuário utilize a aplicação é necessário que esteja logado em sua conta |  ALTA | 
|RNF-006| A autenticação deve ser realizada obrigatoriamente por HTTPS, garantindo a confidencialidade dos dados de login |  MÉDIA | 
|RNF-007| A linguagem a ser utilizada para  o desenvolvimento da aplicação deve ser o C# juntamente com a Entity Framework |  ALTA | 

## Restrições

O projeto está restrito pelos itens apresentados na tabela a seguir.

|ID| Restrição                                             |
|--|-------------------------------------------------------|
|01| O projeto deverá ser entregue até o final do semestre |
|02| O sistema deve suportar no máximo 500 usuários simultâneos na versão inicial |
|03| As doações só poderão ser agendadas dentro do território nacional |
|04| Não será desenvolvido aplicativo mobile nativo, apenas versão web responsiva |

## Diagrama de Caso de Uso

<img width="851" height="747" alt="Image" src="https://github.com/user-attachments/assets/9d2f2734-4315-4096-abb7-c90a8b3958e7" />
