
Imports System.Data.SqlClient


''' <summary>
'''      Classe ClsPassageiros Classe da Tabela Passageiros
'''      Gerado em 26/03/2025 10:22:31
''' </summary>
''' <remarks>
'''      (c) ETLA - PM-2025
''' </remarks>
Public Class ClsPassageiros


    ' -----------------------------------------
    ' Property's da tabela Passageiros
    ' -----------------------------------------

    Public Property Cod_Passageiro As String                                ' Len:  8 - SQL_Type: nvarchar
    Public Property Nome As String                                          ' Len: 50 - SQL_Type: nvarchar
    Public Property FLG_Passe As Boolean                                    ' SQL_Type: bit
    Public Property Num_Cartao As String                                    ' Len: 20 - SQL_Type: nvarchar
    Public Property Data_Nascimento As Date                                 ' SQL_Type: smalldatetime
    Public Property NIF As String                                           ' Len: 10 - SQL_Type: nvarchar
    Public Property email As String                                         ' Len: 30 - SQL_Type: nvarchar
    Public Property TLM As String                                           ' Len: 10 - SQL_Type: nvarchar
    Public Property FLG_Ativo As Boolean                                    ' SQL_Type: bit


    Sub New()
    End Sub


    '--------------------------------------------
    ' Exemplo de criador de Código por contador
    ' Para ser usado no caso de o Cdigo ser gerado
    ' e o contador existir na tabela Empresas
    '---------------------------------------------

    'Friend Shared Function GetNovoCodigo() As String

    'Return "P" & ClsEmpresas.GetContador(enCont.Passageiros).ToString("000")' <-------------- VERIFICAR O Nº de ZEROS

    'End Function


    ''' <summary>
    '''      Function GetPassageiros() Método para devolver a Lista de Passageiros
    '''      Gerado em 26/03/2025 10:22:31
    ''' </summary>
    ''' <returns>
    '''      mListaPassageiros
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function GetPassageiros() As List(Of ClsPassageiros)
        Dim mListaPassageiros As New List(Of ClsPassageiros)

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand
        Dim mRDR As SqlDataReader

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()

        mStrSQL = "SELECT "
        mStrSQL += "ISNULL(Cod_Passageiro,'') As Cod_Passageiro,"
        mStrSQL += "ISNULL(Nome,'') As Nome,"
        mStrSQL += "ISNULL(FLG_Passe,0) As FLG_Passe,"
        mStrSQL += "ISNULL(Num_Cartao,'') As Num_Cartao,"
        mStrSQL += "ISNULL(Data_Nascimento,0) As Data_Nascimento,"
        mStrSQL += "ISNULL(NIF,'') As NIF,"
        mStrSQL += "ISNULL(email,'') As email,"
        mStrSQL += "ISNULL(TLM,'') As TLM,"
        mStrSQL += "ISNULL(FLG_Ativo,1) As FLG_Ativo "
        mStrSQL += "FROM Passageiros "
        mStrSQL += "WHERE FLG_Ativo=1"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        mRDR = mCMD.ExecuteReader

        While mRDR.Read()

            Dim mClsPassageiros As New ClsPassageiros

            With mClsPassageiros
                .Cod_Passageiro = mRDR.GetString(mRDR.GetOrdinal("Cod_Passageiro"))
                .Nome = mRDR.GetString(mRDR.GetOrdinal("Nome"))
                .FLG_Passe = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Passe"))
                .Num_Cartao = mRDR.GetString(mRDR.GetOrdinal("Num_Cartao"))
                .Data_Nascimento = mRDR.GetDateTime(mRDR.GetOrdinal("Data_Nascimento"))
                .NIF = mRDR.GetString(mRDR.GetOrdinal("NIF"))
                .email = mRDR.GetString(mRDR.GetOrdinal("email"))
                .TLM = mRDR.GetString(mRDR.GetOrdinal("TLM"))
                .FLG_Ativo = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ativo"))
            End With


            mListaPassageiros.Add(mClsPassageiros)

        End While

        mRDR.Close()
        mDB.Close()

        Return mListaPassageiros
    End Function

    ''' <summary>
    '''      Function FiltrarPassageiros Método para Filtrar os campos da lista de Passageiros
    '''      Gerado em 26/03/2025 10:22:31
    ''' </summary>
    ''' <returns>
    '''      mListaPassageiros
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function FiltrarPassageiros(ByVal pFiltro As ClsPassageiros) As List(Of ClsPassageiros)
        Dim mListaPassageiros As New List(Of ClsPassageiros)
        Dim mLista As New List(Of ClsPassageiros)

        mListaPassageiros = GetPassageiros()

        mLista = mListaPassageiros.FindAll(Function(x) _
        x.Cod_Passageiro.Contains(pFiltro.Cod_Passageiro)
        )
        '-----------------------------------------------------
        'Pode Colocar em cima mais colunas como esta abaixo...
        '-----------------------------------------------------
        ' AND x.Nome.Contains(pFiltro.Nome) 

        Return mLista
    End Function


    Public Shared Function GetPassageirosByCard(ByVal pCard_Passageiro As String) As ClsPassageiros
        Dim mClsPassageiros As New ClsPassageiros

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand
        Dim mRDR As SqlDataReader

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()
        mCMD.Parameters.AddWithValue("@pCard_Passageiro", pCard_Passageiro)


        mStrSQL = "SELECT "
        mStrSQL += "ISNULL(Cod_Passageiro,'') As Cod_Passageiro,"
        mStrSQL += "ISNULL(Nome,'') As Nome,"
        mStrSQL += "ISNULL(FLG_Passe,0) As FLG_Passe,"
        mStrSQL += "ISNULL(Num_Cartao,'') As Num_Cartao,"
        mStrSQL += "ISNULL(Data_Nascimento,0) As Data_Nascimento,"
        mStrSQL += "ISNULL(NIF,'') As NIF,"
        mStrSQL += "ISNULL(email,'') As email,"
        mStrSQL += "ISNULL(TLM,'') As TLM,"
        mStrSQL += "ISNULL(FLG_Ativo,1) As FLG_Ativo "
        mStrSQL += "FROM Passageiros "
        mStrSQL += "WHERE FLG_Ativo=1 "
        mStrSQL += "AND Num_Cartao=@pCard_Passageiro"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        mRDR = mCMD.ExecuteReader

        If mRDR.Read() Then


            With mClsPassageiros
                .Cod_Passageiro = mRDR.GetString(mRDR.GetOrdinal("Cod_Passageiro"))
                .Nome = mRDR.GetString(mRDR.GetOrdinal("Nome"))
                .FLG_Passe = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Passe"))
                .Num_Cartao = mRDR.GetString(mRDR.GetOrdinal("Num_Cartao"))
                .Data_Nascimento = mRDR.GetDateTime(mRDR.GetOrdinal("Data_Nascimento"))
                .NIF = mRDR.GetString(mRDR.GetOrdinal("NIF"))
                .email = mRDR.GetString(mRDR.GetOrdinal("email"))
                .TLM = mRDR.GetString(mRDR.GetOrdinal("TLM"))
                .FLG_Ativo = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ativo"))
            End With


        End If
        mRDR.Close()
        mDB.Close()

        Return mClsPassageiros
    End Function

    ''' <summary>
    '''      Function GetPassageirosByCod(ByVal pCod_Passageiro As String) Método para decolver uma Classe de Passageiros
    '''      Gerado em 26/03/2025 10:22:31
    ''' </summary>
    ''' <returns>
    '''      mClsPassageiros
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function GetPassageirosByCod(ByVal pCod_Passageiro As String) As ClsPassageiros
        Dim mClsPassageiros As New ClsPassageiros

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand
        Dim mRDR As SqlDataReader

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()
        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pCod_Passageiro)


        mStrSQL = "SELECT "
        mStrSQL += "ISNULL(Cod_Passageiro,'') As Cod_Passageiro,"
        mStrSQL += "ISNULL(Nome,'') As Nome,"
        mStrSQL += "ISNULL(FLG_Passe,0) As FLG_Passe,"
        mStrSQL += "ISNULL(Num_Cartao,'') As Num_Cartao,"
        mStrSQL += "ISNULL(Data_Nascimento,0) As Data_Nascimento,"
        mStrSQL += "ISNULL(NIF,'') As NIF,"
        mStrSQL += "ISNULL(email,'') As email,"
        mStrSQL += "ISNULL(TLM,'') As TLM,"
        mStrSQL += "ISNULL(FLG_Ativo,1) As FLG_Ativo "
        mStrSQL += "FROM Passageiros "
        mStrSQL += "WHERE FLG_Ativo=1 "
        mStrSQL += "AND Cod_Passageiro=@pCod_Passageiro"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        mRDR = mCMD.ExecuteReader

        If mRDR.Read() Then


            With mClsPassageiros
                .Cod_Passageiro = mRDR.GetString(mRDR.GetOrdinal("Cod_Passageiro"))
                .Nome = mRDR.GetString(mRDR.GetOrdinal("Nome"))
                .FLG_Passe = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Passe"))
                .Num_Cartao = mRDR.GetString(mRDR.GetOrdinal("Num_Cartao"))
                .Data_Nascimento = mRDR.GetDateTime(mRDR.GetOrdinal("Data_Nascimento"))
                .NIF = mRDR.GetString(mRDR.GetOrdinal("NIF"))
                .email = mRDR.GetString(mRDR.GetOrdinal("email"))
                .TLM = mRDR.GetString(mRDR.GetOrdinal("TLM"))
                .FLG_Ativo = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ativo"))
            End With


        End If
        mRDR.Close()
        mDB.Close()

        Return mClsPassageiros
    End Function


    ''' <summary>
    '''      Function ModificaPassageiros(ByVal pClsPassageiros As ClsPassageiros) Método para Modificar a TABELA Passageiros
    '''      Gerado em 26/03/2025 10:22:31
    ''' </summary>
    ''' <returns>
    '''      Boolean
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function ModificaPassageiros(ByVal pClsPassageiros As ClsPassageiros) As Boolean
        Dim mReturn As Boolean = True

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand

        mCMD.Parameters.Clear()
        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pClsPassageiros.Cod_Passageiro.Substring(0, IIf(Len(pClsPassageiros.Cod_Passageiro) > 8, 8, Len(pClsPassageiros.Cod_Passageiro))))
        mCMD.Parameters.AddWithValue("@pNome", pClsPassageiros.Nome.Substring(0, IIf(Len(pClsPassageiros.Nome) > 50, 50, Len(pClsPassageiros.Nome))))
        mCMD.Parameters.AddWithValue("@pFLG_Passe", pClsPassageiros.FLG_Passe)
        mCMD.Parameters.AddWithValue("@pNum_Cartao", pClsPassageiros.Num_Cartao.Substring(0, IIf(Len(pClsPassageiros.Num_Cartao) > 20, 20, Len(pClsPassageiros.Num_Cartao))))
        mCMD.Parameters.AddWithValue("@pData_Nascimento", pClsPassageiros.Data_Nascimento)
        mCMD.Parameters.AddWithValue("@pNIF", pClsPassageiros.NIF.Substring(0, IIf(Len(pClsPassageiros.NIF) > 10, 10, Len(pClsPassageiros.NIF))))
        mCMD.Parameters.AddWithValue("@pemail", pClsPassageiros.email.Substring(0, IIf(Len(pClsPassageiros.email) > 30, 30, Len(pClsPassageiros.email))))
        mCMD.Parameters.AddWithValue("@pTLM", pClsPassageiros.TLM.Substring(0, IIf(Len(pClsPassageiros.TLM) > 10, 10, Len(pClsPassageiros.TLM))))


        mStrSQL = "UPDATE Passageiros SET "
        mStrSQL += "Nome=@pNome,"
        mStrSQL += "FLG_Passe=@pFLG_Passe,"
        mStrSQL += "Num_Cartao=@pNum_Cartao,"
        mStrSQL += "Data_Nascimento=@pData_Nascimento,"
        mStrSQL += "NIF=@pNIF,"
        mStrSQL += "email=@pemail,"
        mStrSQL += "TLM=@pTLM "
        mStrSQL += "WHERE Cod_Passageiro=@pCod_Passageiro"


        mDB.ConnectionString = My.Settings.Connection
        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        Try
            mCMD.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("ModificaPassageiros:" + vbCrLf + "Erro ao Gravar!!!" + vbCrLf + ex.ToString)
            mReturn = False
        End Try

        mDB.Close()

        Return mReturn

    End Function


    ''' <summary>
    '''      Function GravaPassageiros(ByVal pNovoPassageiros As ClsPassageiros) Método para Gravar a TABELA Passageiros
    '''      Gerado em 26/03/2025 10:22:31
    ''' </summary>
    ''' <returns>
    '''      Boolean
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function GravaPassageiros(ByVal pNovoPassageiros As ClsPassageiros) As Boolean
        Dim mReturn As Boolean = True

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()


        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pNovoPassageiros.Cod_Passageiro.Substring(0, IIf(Len(pNovoPassageiros.Cod_Passageiro) > 8, 8, Len(pNovoPassageiros.Cod_Passageiro))))
        mCMD.Parameters.AddWithValue("@pNome", pNovoPassageiros.Nome.Substring(0, IIf(Len(pNovoPassageiros.Nome) > 50, 50, Len(pNovoPassageiros.Nome))))
        mCMD.Parameters.AddWithValue("@pFLG_Passe", pNovoPassageiros.FLG_Passe)
        mCMD.Parameters.AddWithValue("@pNum_Cartao", pNovoPassageiros.Num_Cartao.Substring(0, IIf(Len(pNovoPassageiros.Num_Cartao) > 20, 20, Len(pNovoPassageiros.Num_Cartao))))
        mCMD.Parameters.AddWithValue("@pData_Nascimento", pNovoPassageiros.Data_Nascimento)
        mCMD.Parameters.AddWithValue("@pNIF", pNovoPassageiros.NIF.Substring(0, IIf(Len(pNovoPassageiros.NIF) > 10, 10, Len(pNovoPassageiros.NIF))))
        mCMD.Parameters.AddWithValue("@pemail", pNovoPassageiros.email.Substring(0, IIf(Len(pNovoPassageiros.email) > 30, 30, Len(pNovoPassageiros.email))))
        mCMD.Parameters.AddWithValue("@pTLM", pNovoPassageiros.TLM.Substring(0, IIf(Len(pNovoPassageiros.TLM) > 10, 10, Len(pNovoPassageiros.TLM))))
        mCMD.Parameters.AddWithValue("@pFLG_Ativo", pNovoPassageiros.FLG_Ativo)


        mStrSQL = "INSERT INTO Passageiros "
        mStrSQL += "("
        mStrSQL += "Cod_Passageiro,"
        mStrSQL += "Nome,"
        mStrSQL += "FLG_Passe,"
        mStrSQL += "Num_Cartao,"
        mStrSQL += "Data_Nascimento,"
        mStrSQL += "NIF,"
        mStrSQL += "email,"
        mStrSQL += "TLM,"
        mStrSQL += "FLG_Ativo "
        mStrSQL += ") "
        mStrSQL += "VALUES "
        mStrSQL += "("
        mStrSQL += "@pCod_Passageiro,"
        mStrSQL += "@pNome,"
        mStrSQL += "@pFLG_Passe,"
        mStrSQL += "@pNum_Cartao,"
        mStrSQL += "@pData_Nascimento,"
        mStrSQL += "@pNIF,"
        mStrSQL += "@pemail,"
        mStrSQL += "@pTLM,"
        mStrSQL += "1"
        mStrSQL += ")"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        Try
            mCMD.ExecuteNonQuery()
            'ClsEmpresas.GravaContador(enCont.Passageiros)'<<<<-------- Verificar se é  preciso...
        Catch ex As Exception
            MsgBox("GravaPassageiros:" + vbCrLf + "Erro ao Gravar!!!" + vbCrLf + ex.ToString)
            mReturn = False
        End Try

        mDB.Close()

        Return mReturn

    End Function


    ''' <summary>
    '''      Function ApagaPassageiros(ByVal pCod_Passageiro As String) Método para Apagar um Registo da Tabela Passageiros
    '''      Gerado em 26/03/2025 10:22:31
    ''' </summary>
    ''' <returns>
    '''      Boolean
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function ApagaPassageiros(ByVal pCod_Passageiro As String) As Boolean
        Dim mReturn As Boolean = True

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand

        mCMD.Parameters.Clear()

        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pCod_Passageiro)


        mStrSQL = "UPDATE Passageiros SET "
        mStrSQL += "FLG_Ativo=0 "
        mStrSQL += "WHERE Cod_Passageiro=@pCod_Passageiro"


        mDB.ConnectionString = My.Settings.Connection
        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        Try
            mCMD.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("ApagaPassageiros:" + vbCrLf + "Erro ao Gravar!!!" + vbCrLf + ex.ToString)
            mReturn = False
        End Try

        mDB.Close()

        Return mReturn

    End Function
End Class



''' <summary>
'''      Classe PassageirosComparer 
'''      Gerado em 26/03/2025 10:22:31
''' </summary>
''' <remarks>
'''      (c) ETLA - PM-2025
''' </remarks>
Public Class PassageirosComparer
    Implements IEqualityComparer(Of ClsPassageiros)

    Public Function Equals1(ByVal x As ClsPassageiros, ByVal y As ClsPassageiros) As Boolean Implements IEqualityComparer(Of ClsPassageiros).Equals

        If x Is y Then Return True

        If x Is Nothing OrElse y Is Nothing Then Return False

        Return (x.Cod_Passageiro = y.Cod_Passageiro) ' AndAlso (x.Nome = y.Nome)
    End Function

    Public Function GetHashCode1(ByVal pCls As ClsPassageiros) As Integer Implements IEqualityComparer(Of ClsPassageiros).GetHashCode

        If pCls Is Nothing Then Return 0

        'Dim Hash_ClsPassageiros_Nome = pCls.Nome.GetHashCode()
        Dim Hash_ClsPassageiros_Cod_Passageiro = pCls.Cod_Passageiro.GetHashCode()

        Return Hash_ClsPassageiros_Cod_Passageiro 'Xor Hash_ClsPassageiros_Nome
    End Function
End Class
