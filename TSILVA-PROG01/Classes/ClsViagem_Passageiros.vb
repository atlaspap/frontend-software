
Imports System.Data.SqlClient


''' <summary>
'''      Classe ClsViagem_Passageiros Classe da Tabela Viagem_Passageiros
'''      Gerado em 26/03/2025 10:36:38
''' </summary>
''' <remarks>
'''      (c) ETLA - PM-2025
''' </remarks>
Public Class ClsViagem_Passageiros


    ' -----------------------------------------
    ' Property's da tabela Viagem_Passageiros
    ' -----------------------------------------

    Public Property Cod_Viagem As String                                    ' Len:  8 - SQL_Type: nvarchar
    Public Property Cod_Passageiro As String                                ' Len:  5 - SQL_Type: nvarchar
    Public ReadOnly Property Nome As String
        Get
            Return ClsPassageiros.GetPassageirosByCod(Cod_Passageiro).Nome
        End Get
    End Property

    Public Property Paragem_Inicio As String                                ' Len:  8 - SQL_Type: nvarchar
    Public Property Paragem_Fim As String                                   ' Len:  8 - SQL_Type: nvarchar
    Public ReadOnly Property Destino_Descritivo As String
        Get
            Return ClsParagens.GetParagensByCod(Paragem_Fim).Descritivo
        End Get
    End Property
    Public Property Desconto As Integer                                     ' SQL_Type: smallint
    Public Property FLG_Ida_Volta As Boolean                                ' SQL_Type: bit
    Public Property Preco As Decimal                                        ' SQL_Type: decimal
    Public Property FLG_Ativo As Boolean                                    ' SQL_Type: bit


    Sub New()
    End Sub

    Sub New(ByVal pCod_Viagem As String, ByVal pCod_Passageiro As String, ByVal pParagem_Inicio As String, ByVal pParagem_Fim As String)
        Cod_Viagem = pCod_Viagem
        Cod_Passageiro = pCod_Passageiro
        Paragem_Inicio = pParagem_Inicio
        Paragem_Fim = pParagem_Fim
        Desconto = 0
        FLG_Ida_Volta = 0
        Preco = 0D


    End Sub

    '--------------------------------------------
    ' Exemplo de criador de Código por contador
    ' Para ser usado no caso de o Cdigo ser gerado
    ' e o contador existir na tabela Empresas
    '---------------------------------------------

    'Friend Shared Function GetNovoCodigo() As String

    'Return "V" & ClsEmpresas.GetContador(enCont.Viagem_Passageiros).ToString("000")' <-------------- VERIFICAR O Nº de ZEROS

    'End Function


    ''' <summary>
    '''      Function GetViagem_Passageiros() Método para devolver a Lista de Viagem_Passageiros
    '''      Gerado em 26/03/2025 10:36:38
    ''' </summary>
    ''' <returns>
    '''      mListaViagem_Passageiros
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function GetViagem_Passageiros() As List(Of ClsViagem_Passageiros)
        Dim mListaViagem_Passageiros As New List(Of ClsViagem_Passageiros)

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand
        Dim mRDR As SqlDataReader

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()

        mStrSQL = "SELECT "
        mStrSQL += "ISNULL(Cod_Viagem,'') As Cod_Viagem,"
        mStrSQL += "ISNULL(Cod_Passageiro,'') As Cod_Passageiro,"
        mStrSQL += "ISNULL(Paragem_Inicio,'') As Paragem_Inicio,"
        mStrSQL += "ISNULL(Paragem_Fim,'') As Paragem_Fim,"
        mStrSQL += "ISNULL(Desconto,0) As Desconto,"
        mStrSQL += "ISNULL(FLG_Ida_Volta,0) As FLG_Ida_Volta,"
        mStrSQL += "ISNULL(Preco,0) As Preco,"
        mStrSQL += "ISNULL(FLG_Ativo,1) As FLG_Ativo "
        mStrSQL += "FROM Viagem_Passageiros "
        mStrSQL += "WHERE FLG_Ativo=1"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        mRDR = mCMD.ExecuteReader

        While mRDR.Read()

            Dim mClsViagem_Passageiros As New ClsViagem_Passageiros

            With mClsViagem_Passageiros
                .Cod_Viagem = mRDR.GetString(mRDR.GetOrdinal("Cod_Viagem"))
                .Cod_Passageiro = mRDR.GetString(mRDR.GetOrdinal("Cod_Passageiro"))
                .Paragem_Inicio = mRDR.GetString(mRDR.GetOrdinal("Paragem_Inicio"))
                .Paragem_Fim = mRDR.GetString(mRDR.GetOrdinal("Paragem_Fim"))
                .Desconto = mRDR.GetValue(mRDR.GetOrdinal("Desconto"))
                .FLG_Ida_Volta = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ida_Volta"))
                .Preco = mRDR.GetDecimal(mRDR.GetOrdinal("Preco"))
                .FLG_Ativo = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ativo"))
            End With


            mListaViagem_Passageiros.Add(mClsViagem_Passageiros)

        End While

        mRDR.Close()
        mDB.Close()

        Return mListaViagem_Passageiros
    End Function

    ''' <summary>
    '''      Function FiltrarViagem_Passageiros Método para Filtrar os campos da lista de Viagem_Passageiros
    '''      Gerado em 26/03/2025 10:36:38
    ''' </summary>
    ''' <returns>
    '''      mListaViagem_Passageiros
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function FiltrarViagem_Passageiros(ByVal pFiltro As ClsViagem_Passageiros) As List(Of ClsViagem_Passageiros)
        Dim mListaViagem_Passageiros As New List(Of ClsViagem_Passageiros)
        Dim mLista As New List(Of ClsViagem_Passageiros)

        mListaViagem_Passageiros = GetViagem_Passageiros()

        mLista = mListaViagem_Passageiros.FindAll(Function(x) _
        x.Cod_Viagem.Contains(pFiltro.Cod_Viagem)
        )
        '-----------------------------------------------------
        'Pode Colocar em cima mais colunas como esta abaixo...
        '-----------------------------------------------------
        ' AND x.Cod_Passageiro.Contains(pFiltro.Cod_Passageiro) 

        Return mLista
    End Function


    ''' <summary>
    '''      Function GetViagem_PassageirosByCod(ByVal pCod_Viagem As String) Método para decolver uma Classe de Viagem_Passageiros
    '''      Gerado em 26/03/2025 10:36:38
    ''' </summary>
    ''' <returns>
    '''      mClsViagem_Passageiros
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function GetViagem_PassageirosByCod(ByVal pCod_Viagem As String) As List(Of ClsViagem_Passageiros)
        Dim mLista_Passageiros As New List(Of ClsViagem_Passageiros)


        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand
        Dim mRDR As SqlDataReader

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()
        mCMD.Parameters.AddWithValue("@pCod_Viagem", pCod_Viagem)


        mStrSQL = "SELECT "
        mStrSQL += "ISNULL(Cod_Viagem,'') As Cod_Viagem,"
        mStrSQL += "ISNULL(Cod_Passageiro,'') As Cod_Passageiro,"
        mStrSQL += "ISNULL(Paragem_Inicio,'') As Paragem_Inicio,"
        mStrSQL += "ISNULL(Paragem_Fim,'') As Paragem_Fim,"
        mStrSQL += "ISNULL(Desconto,0) As Desconto,"
        mStrSQL += "ISNULL(FLG_Ida_Volta,0) As FLG_Ida_Volta,"
        mStrSQL += "ISNULL(Preco,0) As Preco,"
        mStrSQL += "ISNULL(FLG_Ativo,1) As FLG_Ativo "
        mStrSQL += "FROM Viagem_Passageiros "
        mStrSQL += "WHERE FLG_Ativo=1 "
        mStrSQL += "AND Cod_Viagem=@pCod_Viagem"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        mRDR = mCMD.ExecuteReader

        While mRDR.Read()

            Dim mClsViagem_Passageiros As New ClsViagem_Passageiros

            With mClsViagem_Passageiros
                .Cod_Viagem = mRDR.GetString(mRDR.GetOrdinal("Cod_Viagem"))
                .Cod_Passageiro = mRDR.GetString(mRDR.GetOrdinal("Cod_Passageiro"))
                .Paragem_Inicio = mRDR.GetString(mRDR.GetOrdinal("Paragem_Inicio"))
                .Paragem_Fim = mRDR.GetString(mRDR.GetOrdinal("Paragem_Fim"))
                .Desconto = mRDR.GetValue(mRDR.GetOrdinal("Desconto"))
                .FLG_Ida_Volta = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ida_Volta"))
                .Preco = mRDR.GetDecimal(mRDR.GetOrdinal("Preco"))
                .FLG_Ativo = mRDR.GetBoolean(mRDR.GetOrdinal("FLG_Ativo"))
            End With

            mLista_Passageiros.Add(mClsViagem_Passageiros)
        End While
        mRDR.Close()
        mDB.Close()

        Return mLista_Passageiros
    End Function


    ''' <summary>
    '''      Function ModificaViagem_Passageiros(ByVal pClsViagem_Passageiros As ClsViagem_Passageiros) Método para Modificar a TABELA Viagem_Passageiros
    '''      Gerado em 26/03/2025 10:36:38
    ''' </summary>
    ''' <returns>
    '''      Boolean
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function ModificaViagem_Passageiros(ByVal pClsViagem_Passageiros As ClsViagem_Passageiros) As Boolean
        Dim mReturn As Boolean = True

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand

        mCMD.Parameters.Clear()
        mCMD.Parameters.AddWithValue("@pCod_Viagem", pClsViagem_Passageiros.Cod_Viagem.Substring(0, IIf(Len(pClsViagem_Passageiros.Cod_Viagem) > 8, 8, Len(pClsViagem_Passageiros.Cod_Viagem))))
        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pClsViagem_Passageiros.Cod_Passageiro.Substring(0, IIf(Len(pClsViagem_Passageiros.Cod_Passageiro) > 5, 5, Len(pClsViagem_Passageiros.Cod_Passageiro))))
        mCMD.Parameters.AddWithValue("@pParagem_Inicio", pClsViagem_Passageiros.Paragem_Inicio.Substring(0, IIf(Len(pClsViagem_Passageiros.Paragem_Inicio) > 8, 8, Len(pClsViagem_Passageiros.Paragem_Inicio))))
        mCMD.Parameters.AddWithValue("@pParagem_Fim", pClsViagem_Passageiros.Paragem_Fim.Substring(0, IIf(Len(pClsViagem_Passageiros.Paragem_Fim) > 8, 8, Len(pClsViagem_Passageiros.Paragem_Fim))))
        mCMD.Parameters.AddWithValue("@pDesconto", pClsViagem_Passageiros.Desconto)
        mCMD.Parameters.AddWithValue("@pFLG_Ida_Volta", pClsViagem_Passageiros.FLG_Ida_Volta)
        mCMD.Parameters.AddWithValue("@pPreco", pClsViagem_Passageiros.Preco)


        mStrSQL = "UPDATE Viagem_Passageiros SET "
        mStrSQL += "Cod_Passageiro=@pCod_Passageiro,"
        mStrSQL += "Paragem_Inicio=@pParagem_Inicio,"
        mStrSQL += "Paragem_Fim=@pParagem_Fim,"
        mStrSQL += "Desconto=@pDesconto,"
        mStrSQL += "FLG_Ida_Volta=@pFLG_Ida_Volta,"
        mStrSQL += "Preco=@pPreco "
        mStrSQL += "WHERE Cod_Viagem=@pCod_Viagem"


        mDB.ConnectionString = My.Settings.Connection
        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        Try
            mCMD.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("ModificaViagem_Passageiros:" + vbCrLf + "Erro ao Gravar!!!" + vbCrLf + ex.ToString)
            mReturn = False
        End Try

        mDB.Close()

        Return mReturn

    End Function


    ''' <summary>
    '''      Function GravaViagem_Passageiros(ByVal pNovoViagem_Passageiros As ClsViagem_Passageiros) Método para Gravar a TABELA Viagem_Passageiros
    '''      Gerado em 26/03/2025 10:36:38
    ''' </summary>
    ''' <returns>
    '''      Boolean
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function GravaViagem_Passageiros(ByVal pNovoViagem_Passageiros As ClsViagem_Passageiros) As Boolean
        Dim mReturn As Boolean = True

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand

        mDB.ConnectionString = My.Settings.Connection
        mCMD.Parameters.Clear()


        mCMD.Parameters.AddWithValue("@pCod_Viagem", pNovoViagem_Passageiros.Cod_Viagem.Substring(0, IIf(Len(pNovoViagem_Passageiros.Cod_Viagem) > 8, 8, Len(pNovoViagem_Passageiros.Cod_Viagem))))
        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pNovoViagem_Passageiros.Cod_Passageiro.Substring(0, IIf(Len(pNovoViagem_Passageiros.Cod_Passageiro) > 5, 5, Len(pNovoViagem_Passageiros.Cod_Passageiro))))
        mCMD.Parameters.AddWithValue("@pParagem_Inicio", pNovoViagem_Passageiros.Paragem_Inicio.Substring(0, IIf(Len(pNovoViagem_Passageiros.Paragem_Inicio) > 8, 8, Len(pNovoViagem_Passageiros.Paragem_Inicio))))
        mCMD.Parameters.AddWithValue("@pParagem_Fim", pNovoViagem_Passageiros.Paragem_Fim.Substring(0, IIf(Len(pNovoViagem_Passageiros.Paragem_Fim) > 8, 8, Len(pNovoViagem_Passageiros.Paragem_Fim))))
        mCMD.Parameters.AddWithValue("@pDesconto", pNovoViagem_Passageiros.Desconto)
        mCMD.Parameters.AddWithValue("@pFLG_Ida_Volta", pNovoViagem_Passageiros.FLG_Ida_Volta)
        mCMD.Parameters.AddWithValue("@pPreco", pNovoViagem_Passageiros.Preco)
        mCMD.Parameters.AddWithValue("@pFLG_Ativo", pNovoViagem_Passageiros.FLG_Ativo)


        mStrSQL = "INSERT INTO Viagem_Passageiros "
        mStrSQL += "("
        mStrSQL += "Cod_Viagem,"
        mStrSQL += "Cod_Passageiro,"
        mStrSQL += "Paragem_Inicio,"
        mStrSQL += "Paragem_Fim,"
        mStrSQL += "Desconto,"
        mStrSQL += "FLG_Ida_Volta,"
        mStrSQL += "Preco,"
        mStrSQL += "FLG_Ativo "
        mStrSQL += ") "
        mStrSQL += "VALUES "
        mStrSQL += "("
        mStrSQL += "@pCod_Viagem,"
        mStrSQL += "@pCod_Passageiro,"
        mStrSQL += "@pParagem_Inicio,"
        mStrSQL += "@pParagem_Fim,"
        mStrSQL += "@pDesconto,"
        mStrSQL += "@pFLG_Ida_Volta,"
        mStrSQL += "@pPreco,"
        mStrSQL += "1"
        mStrSQL += ")"


        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        Try
            mCMD.ExecuteNonQuery()
            'ClsEmpresas.GravaContador(enCont.Viagem_Passageiros)'<<<<-------- Verificar se é  preciso...
        Catch ex As Exception
            MsgBox("GravaViagem_Passageiros:" + vbCrLf + "Erro ao Gravar!!!" + vbCrLf + ex.ToString)
            mReturn = False
        End Try

        mDB.Close()

        Return mReturn

    End Function


    ''' <summary>
    '''      Function ApagaViagem_Passageiros(ByVal pCod_Viagem As String) Método para Apagar um Registo da Tabela Viagem_Passageiros
    '''      Gerado em 26/03/2025 10:36:38
    ''' </summary>
    ''' <returns>
    '''      Boolean
    ''' </returns>
    ''' <remarks>
    '''      (c) ETLA - PM-2025
    ''' </remarks>
    Public Shared Function ApagaViagem_Passageiros(ByVal pCod_Viagem As String, ByVal pCod_Passageiro As String) As Boolean
        Dim mReturn As Boolean = True

        Dim mStrSQL As String
        Dim mDB As New SqlConnection
        Dim mCMD As New SqlCommand

        mCMD.Parameters.Clear()

        mCMD.Parameters.AddWithValue("@pCod_Viagem", pCod_Viagem)
        mCMD.Parameters.AddWithValue("@pCod_Passageiro", pCod_Passageiro)


        mStrSQL = "UPDATE Viagem_Passageiros SET "
        mStrSQL += "FLG_Ativo=0 "
        mStrSQL += "WHERE Cod_Viagem=@pCod_Viagem "
        mStrSQL += "AND Cod_Passageiro=@pCod_Passageiro"


        mDB.ConnectionString = My.Settings.Connection
        mCMD.CommandText = mStrSQL
        mDB.Open()
        mCMD.Connection = mDB

        Try
            mCMD.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("ApagaViagem_Passageiros:" + vbCrLf + "Erro ao Gravar!!!" + vbCrLf + ex.ToString)
            mReturn = False
        End Try

        mDB.Close()

        Return mReturn

    End Function
End Class



''' <summary>
'''      Classe Viagem_PassageirosComparer 
'''      Gerado em 26/03/2025 10:36:38
''' </summary>
''' <remarks>
'''      (c) ETLA - PM-2025
''' </remarks>
Public Class Viagem_PassageirosComparer
    Implements IEqualityComparer(Of ClsViagem_Passageiros)

    Public Function Equals1(ByVal x As ClsViagem_Passageiros, ByVal y As ClsViagem_Passageiros) As Boolean Implements IEqualityComparer(Of ClsViagem_Passageiros).Equals

        If x Is y Then Return True

        If x Is Nothing OrElse y Is Nothing Then Return False

        Return (x.Cod_Viagem = y.Cod_Viagem) ' AndAlso (x.Cod_Passageiro = y.Cod_Passageiro)
    End Function

    Public Function GetHashCode1(ByVal pCls As ClsViagem_Passageiros) As Integer Implements IEqualityComparer(Of ClsViagem_Passageiros).GetHashCode

        If pCls Is Nothing Then Return 0

        'Dim Hash_ClsViagem_Passageiros_Cod_Passageiro = pCls.Cod_Passageiro.GetHashCode()
        Dim Hash_ClsViagem_Passageiros_Cod_Viagem = pCls.Cod_Viagem.GetHashCode()

        Return Hash_ClsViagem_Passageiros_Cod_Viagem 'Xor Hash_ClsViagem_Passageiros_Cod_Passageiro
    End Function
End Class
