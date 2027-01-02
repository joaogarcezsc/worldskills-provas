AquaResilience — estrutura inicial da solução (.NET 8)

A solução contém exatamente três projetos:
1. AquaResilience.Control.Contracts — modelos e interfaces do Apêndice A.
2. AquaResilience.Control.Services — classes com assinaturas prontas para implementar.
3. AquaResilience.Console — ponto de entrada para criar os dados do Apêndice B e o menu.

IMPORTANTE:
- Contracts foi montado conforme o Apêndice A e deve permanecer sem alterações.
- Services contém apenas os esqueletos; os TODOs são para você implementar.
- Os métodos estão com NotImplementedException intencionalmente como marcadores de implementação.
  Remova essas exceções ao implementar cada método: o enunciado exige que os serviços nunca lancem exceções.
- Os dados de exemplo devem ser escritos no código do Console, conforme a página 9.
- Não há CSV, Excel ou JSON porque a prova não pede leitura de arquivos.
- Abra AquaResilience.sln no Visual Studio.
