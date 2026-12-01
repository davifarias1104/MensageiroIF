// O xUnit executa classes de teste diferentes em paralelo por padrão, e algum recurso compartilhado entre os testes
// está sendo acessado simultaneamente por dois testes ao mesmo tempo.
// Gerando um erro no teste "Login_Presenca_de_Mensagem_e_Historico()"

// Essa linha instrui o xUnit a rodar um teste por vez, evitando o erro.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
