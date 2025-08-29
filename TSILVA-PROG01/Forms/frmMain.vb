Imports DevExpress.Data.Async
Imports DevExpress.DataAccess.ObjectBinding
Imports DevExpress.UIAutomation
Imports DevExpress.XtraReports.Design
Imports DevExpress.XtraTab
Imports Infragistics.Win.Misc
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinLiveTileView
Imports Infragistics.Win.UltraWinTabControl

Public Class frmMain

    Dim mCod_Motorista = ClsEntidades.GetEntidadesByCard(frmLogin.mCard_Entidade).Cod_Entidade
    Dim mPassageiro As New ClsPassageiros
    Dim mPassageiro_Cartao As String

    Dim mLista_VPassageiros As New List(Of ClsViagem_Passageiros)

    Dim mViagem As New ClsViagens
    Dim mLista_Viagens As New List(Of ClsViagens)

    Dim mFLG_Viagem As Boolean = False
    Dim mGravou As Boolean

    Dim mIndexRow As Integer = 0
    Dim mLista_VParagens As New List(Of ClsViagem_Paragens)

    Dim mLista_P As New List(Of ClsViagem_Paragens)

    Dim mHora As DateTime
    Dim mDiff As DateTime

    Dim mPath As String = Application.StartupPath + "\..\..\Images\Entidades\"

    Dim mPath2 As String = Application.StartupPath + "\..\..\Images\"
    Dim mTg As TileGroup

    Dim mCod_Viagem As String
    Dim mParagem_Atual As String
    Dim mDestino As String
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles Me.Load
        FRM_LOAD1()
        Load_Main()
    End Sub
    Private Sub frmMain_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        End
    End Sub
    Async Sub FRM_LOAD1()
        Await WebView21.EnsureCoreWebView2Async(Nothing)
    End Sub
    Sub Load_Main()

        Setup_Comps(False)

        Config_ugViagens()
        Load_Viagens()
        Load_Sidebar()

    End Sub
    Sub Load_Sidebar()
        Dim mMotorista As ClsEntidades
        mMotorista = ClsEntidades.GetEntidadesByCod(mCod_Motorista)

        lblWelcome.Text = "Bem-vindo, " & mMotorista.Nome & "."

        With mMotorista
            If Trim(.Cod_Imagem) <> "" Then
                Try
                    PictureBox1.Image = Image.FromFile(mPath + .Cod_Imagem)
                    PictureBox1.Image.Tag = .Cod_Imagem
                Catch ex As Exception
                    MsgBox("Erro em colocar a imagem na PB1")
                End Try
            Else
                PictureBox1.Image = Image.FromFile(mPath + "Default.png")
                PictureBox1.Image.Tag = .Cod_Imagem
            End If
        End With
    End Sub
    Sub Setup_Comps(Optional ByVal pBool As Boolean = False)
        mHora_TE.ReadOnly = True

        If Not pBool Then
            lblDescritivo.Hide()
            ugParagens.Hide()
        End If

        xtpParagens.Enabled = pBool
        xtpMapa.Enabled = pBool
        xtpPassageiro.Enabled = pBool
    End Sub

    Sub Load_Viagens()

        mLista_Viagens = ClsViagens.GetViagensByDriver(mCod_Motorista)

        ugViagens.DataSource = mLista_Viagens
        ugViagens.Refresh()
    End Sub

    Sub Config_ugViagens()
        ugViagens.ContextMenuStrip = cmsViagens

        With ugViagens.DisplayLayout.Bands(0)

            .Override.HeaderClickAction = HeaderClickAction.Select

            .Columns("SIGLA_Tipo_Viagem").Hidden = True
            .Columns("Tipo_Viagem").Hidden = True
            .Columns("FLG_Ativo").Hidden = True
            .Columns("Cod_Viatura").Hidden = True
            .Columns("FLG_Estado").Hidden = True
            .Columns("Cod_Motorista").Hidden = True
            .Columns("Num_Paragens").Hidden = True
            .Columns("Num_KM").Hidden = True
            .Columns("Nome_Motorista").Hidden = True

            .Columns("Cod_Viagem").Header.Caption = "Cod. Viagem"
            .Columns("Cod_Viagem").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Viagem").Width = 25
            .Columns("Cod_Viagem").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Viagem").CellActivation = Activation.NoEdit

            .Columns("Descritivo").Header.Caption = "Descritivo Viagem"
            .Columns("Descritivo").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Descritivo").Width = 270
            .Columns("Descritivo").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Descritivo").CellActivation = Activation.NoEdit

            .Columns("DESC_Tipo_Viagem").Header.Caption = "Tipo de Viagem"
            .Columns("DESC_Tipo_Viagem").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("DESC_Tipo_Viagem").Width = 130
            .Columns("DESC_Tipo_Viagem").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("DESC_Tipo_Viagem").CellActivation = Activation.NoEdit

            .Columns("Viatura").Header.Caption = "Viatura"
            .Columns("Viatura").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Viatura").Width = 182
            .Columns("Viatura").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Viatura").CellActivation = Activation.NoEdit

            .Columns("Cod_Rota").Header.Caption = "Cod. Rota"
            .Columns("Cod_Rota").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Rota").Width = 25
            .Columns("Cod_Rota").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Rota").CellActivation = Activation.NoEdit

            .Columns("Dia_Semana").Header.Caption = "Dia da Semana"
            .Columns("Dia_Semana").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Dia_Semana").Width = 30
            .Columns("Dia_Semana").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Dia_Semana").CellActivation = Activation.NoEdit

            .Columns("Data_Viagem").Header.Caption = "Data da Viagem"
            .Columns("Data_Viagem").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Data_Viagem").Width = 120
            .Columns("Data_Viagem").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Data_Viagem").CellActivation = Activation.NoEdit

            .Columns("ETD").Header.Caption = "ETD"
            .Columns("ETD").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ETD").Width = 70
            .Columns("ETD").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ETD").CellActivation = Activation.NoEdit

            .Columns("ATD").Header.Caption = "ATD"
            .Columns("ATD").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ATD").Width = 70
            .Columns("ATD").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ATD").CellActivation = Activation.NoEdit



        End With
    End Sub

    Private Sub cmsIniciar_Click(sender As Object, e As EventArgs) Handles cmsIniciar.Click
        Iniciar_Viagem()
    End Sub

    Sub Iniciar_Viagem()

        mCod_Viagem = ugViagens.Rows(ugViagens.ActiveRow.Index).GetCellValue("Cod_Viagem")
        Dim mDescritivo_Viagem = ugViagens.Rows(ugViagens.ActiveRow.Index).GetCellValue("Descritivo")
        mViagem = mLista_Viagens.Find(Function(X) X.Cod_Viagem = mCod_Viagem)
        mHora = mViagem.Data_Viagem

        mFLG_Viagem = True

        xtpViagens.Enabled = False
        xtpParagens.Enabled = True
        xtpMapa.Enabled = True
        XtraTabControl1.SelectedTabPage = xtpMapa

        lblWelcome.Text = "Paragens da Viagem:"
        lblDescritivo.Show()
        lblDescritivo.Text = mDescritivo_Viagem
        ugParagens.Show()

        Timer1.Start()

        Load_Viagem(mCod_Viagem)
        Load_Passageiros()

    End Sub

    Sub Load_Viagem(ByVal pCod_Viagem As String)

        mViagem = ClsViagens.GetViagensByCod(pCod_Viagem)

        Load_Mapa(mLista_P)
        Load_Paragens(mViagem)
    End Sub

    Sub Load_Paragens(ByVal pViagem As ClsViagens)
        mViagem = mViagem

        Dim mLista_P As New List(Of ClsViagem_Paragens)
        mLista_P = ClsViagem_Paragens.GetViagem_ParagensByCod(mViagem.Cod_Viagem).OrderBy(Function(p) p.Ordem).ToList()
        Config_ugParagens()

        ugParagens.DataSource = mLista_P
        ugParagens.Refresh()

        'Draw_Paragem(mIndexRow)

        Load_TileView(mLista_P, False)
    End Sub

    Sub Config_ugPassageiros()
        With ugPassageiros.DisplayLayout.Bands(0)
            .Override.HeaderClickAction = HeaderClickAction.Select

            .Columns("FLG_Ativo").Hidden = True
            .Columns("Cod_Passageiro").Hidden = True
            .Columns("Cod_Viagem").Hidden = True
            .Columns("Paragem_Inicio").Hidden = True
            .Columns("Paragem_Fim").Hidden = True
            .Columns("Desconto").Hidden = True
            .Columns("FLG_Ida_Volta").Hidden = True
            .Columns("Preco").Hidden = True

            .Columns("Nome").Header.Caption = "Nome"
            .Columns("Nome").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Nome").Width = 140
            .Columns("Nome").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Nome").CellActivation = Activation.NoEdit

            .Columns("Destino_Descritivo").Header.Caption = "Destino"
            .Columns("Destino_Descritivo").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Destino_Descritivo").Width = 140
            .Columns("Destino_Descritivo").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Destino_Descritivo").CellActivation = Activation.NoEdit
        End With
    End Sub
    Sub Config_ugParagens()
        With ugParagens.DisplayLayout.Bands(0)

            .Override.HeaderClickAction = HeaderClickAction.Select
            .SortedColumns.Clear()
            .SortedColumns.Add("Ordem", False)

            .Columns("FLG_Ativo").Hidden = True
            .Columns("Ordem").Hidden = False
            .Columns("Loc01").Hidden = True
            .Columns("Loc02").Hidden = True
            .Columns("Localizacao").Hidden = True
            .Columns("Cod_Viagem").Hidden = True
            .Columns("Cod_Paragem").Hidden = True
            .Columns("ATD").Hidden = True


            .Columns("Ordem").Header.Caption = "Ordem"
            .Columns("Ordem").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Ordem").Width = 74
            .Columns("Ordem").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Ordem").CellActivation = Activation.NoEdit

            .Columns("Cod_Paragem").Header.Caption = "Cod. Paragem"
            .Columns("Cod_Paragem").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Paragem").Width = 70
            .Columns("Cod_Paragem").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Paragem").CellActivation = Activation.NoEdit


            .Columns("Descritivo").Header.Caption = "Paragem"
            .Columns("Descritivo").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Descritivo").Width = 300
            .Columns("Descritivo").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Descritivo").CellActivation = Activation.NoEdit

            .Columns("ETD").Header.Caption = "ETD"
            .Columns("ETD").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ETD").Width = 170
            .Columns("ETD").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ETD").CellActivation = Activation.NoEdit

            .Columns("ATD").Header.Caption = "ATD"
            .Columns("ATD").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ATD").Width = 90
            .Columns("ATD").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("ATD").CellActivation = Activation.NoEdit

            .Columns("Cod_Viagem").Header.Caption = "Cod. Rota"
            .Columns("Cod_Viagem").Header.Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Viagem").Width = 70
            .Columns("Cod_Viagem").CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
            .Columns("Cod_Viagem").CellActivation = Activation.NoEdit
        End With
    End Sub

    'Sub Draw_Paragem(ByVal pIndex As Integer)
    '    If pIndex >= 0 Then
    '        For Each mRow As UltraGridRow In ugParagens.Rows
    '            mRow.Appearance.BackColor = Color.White
    '        Next
    '        ugParagens.Rows(pIndex).Appearance.BackColor = ColorTranslator.FromHtml("#00A2FF")
    '    End If
    'End Sub

    Sub Load_TileView(ByVal pLista_P As List(Of ClsViagem_Paragens), ByVal pRemove As Boolean)
        mLista_P = pLista_P
        Dim mImagem As String

        UltraLiveTileView1.TileSizing = TileSizing.Small

        If pRemove = True Then
            mLista_P.RemoveAt(0)
            Load_Mapa(mLista_P)
        End If

        Try
            UltraLiveTileView1.Groups.Clear()
            mTg = UltraLiveTileView1.Groups.Add("Paragens")
        Catch ex As Exception

        End Try

        For Each mParagens As ClsViagem_Paragens In mLista_P
            With mParagens
                Dim mTile As StaticTile

                mTg.Text = "Paragens"
                mTile = mTg.Tiles.AddStaticTile(.Cod_Paragem)
                mTile.DefaultView.Text = mParagens.Descritivo
                mTile.Tag = .Cod_Paragem

                mImagem = mPath2 + "BUS_STOP.png"
                mTile.DefaultView.Image.AllResolutions.Image = Image.FromFile(mImagem)

            End With
        Next

    End Sub

    Async Sub Load_Mapa(ByVal pLista_P As List(Of ClsViagem_Paragens))
        Dim strGoogle As String = "https://www.google.com/maps/dir/"

        Dim mMax As Integer = mLista_P.Count

        For i = 0 To mMax - 1
            Dim mLoc As String = ClsParagens.GetParagensByCod(pLista_P(i).Cod_Paragem).Localizacao
            strGoogle += mLoc & "/"
        Next

        Await Task.Delay(1300)

        If WebView21.CoreWebView2 IsNot Nothing Then
            WebView21.CoreWebView2.Navigate(strGoogle)
        Else
            MessageBox.Show("Erro: CoreWebView2 não foi inicializado.")
        End If
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If mFLG_Viagem = True Then
            MsgBox("Você não pode encerrar sessão durante uma viagem, termine a viagem ou contacte um superior ou administrador.", MsgBoxStyle.OkOnly, "ATLAS - MOTORISTA")
        Else
            Me.Hide()
            frmLogin.Show()
        End If
    End Sub
    Private Sub TextEditParagem_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextEditParagem.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            SendKeys.Send("{TAB}")
            e.Handled = True
            If TextEditParagem.Text <> "" Then
                mPassageiro_Cartao = TextEditParagem.Text
                If Verifica_Passageiro(mPassageiro_Cartao) = True Then
                    xtpPassageiro.Enabled = False
                    xtpParagens.Enabled = True
                    XtraTabControl1.SelectedTabPage = xtpParagens
                Else
                    MsgBox("O cartão utilizado não está associado a nenhum passageiro.")
                End If
            End If
        End If
    End Sub

    Function Verifica_Passageiro(ByVal pNum_Card As String) As Boolean
        Dim mReturn As Boolean = False
        mPassageiro = ClsPassageiros.GetPassageirosByCard(pNum_Card)

        Return mReturn = IsNothing(mPassageiro)
    End Function
    Sub Add_Passageiro(ByVal pNum_Card As String)

        Dim mViagem_Passageiro As New ClsViagem_Passageiros

        With mViagem_Passageiro
            .Cod_Passageiro = mPassageiro.Cod_Passageiro
            .Cod_Viagem = mCod_Viagem
            .Desconto = 0
            .Paragem_Inicio = mParagem_Atual
            .Paragem_Fim = mDestino
            .Preco = Calcula_Preco_Bilhete()
            .FLG_Ida_Volta = False
            .FLG_Ativo = True
        End With

        Cria_Fatura_Recibo(mViagem_Passageiro)

        mLista_VPassageiros.Add(mViagem_Passageiro)

        If Not mViagem_Passageiro Is Nothing Then
            ClsViagem_Passageiros.GravaViagem_Passageiros(mViagem_Passageiro)
        End If

        Load_Passageiros()
    End Sub

    Sub Load_Passageiros()
        Dim mLista_Passageiros As New List(Of ClsViagem_Passageiros)

        mLista_Passageiros = ClsViagem_Passageiros.GetViagem_PassageirosByCod(mCod_Viagem)


        ugPassageiros.DataSource = Nothing
        ugPassageiros.DataSource = mLista_Passageiros
        ugPassageiros.Refresh()

        Config_ugPassageiros()

    End Sub
    Sub Tempo_Espera()


        ' Dim mMax_Par As Integer = ugParagens.Rows.Count

        ugParagens.Refresh()

        If ugParagens.Rows.Count = 0 Then
            Timer1.Stop()
            Dim mResposta As MsgBoxResult = MsgBoxResult.Ok

            mResposta = MsgBox("Chegou ao último destino, viagem terminada.", MsgBoxStyle.OkOnly, "ATLAS - VIAGEM CONCLUÍDA")

            If mResposta = MsgBoxResult.Ok Then

                mFLG_Viagem = False
                xtpMapa.Enabled = False
                xtpParagens.Enabled = False
                xtpPassageiro.Enabled = False
                xtpViagens.Enabled = True
                XtraTabControl1.SelectedTabPage = xtpViagens

            End If
        Else

            Dim mUltima_Paragem As String = ugParagens.Rows(ugParagens.Rows.Count - 1).GetCellValue("Cod_Paragem")

            If Not mParagem_Atual = mUltima_Paragem Then
                Dim mHora_Atual As DateTime = ugParagens.Rows(0).GetCellValue("ETD")

                If Not mHora_Atual = mHora Then
                    mHora = mHora.AddSeconds(30)
                    mHora_TE.Text = Format(mHora, "dd/MM HH:mm")
                Else
                    xtpPassageiro.Enabled = True
                    Me.XtraTabControl1.SelectedTabPage = xtpPassageiro
                    mParagem_Atual = ugParagens.Rows(0).GetCellValue("Cod_Paragem")
                    Remove_Passageiros(mParagem_Atual)
                    TextEditParagem.Focus()
                    Load_TileView(mLista_P, True)
                    Timer1.Stop()
                End If
            End If
        End If
    End Sub

    Sub Remove_Passageiros(ByVal pParagem_Atual As String)
        Dim mLista_Passageiros As New List(Of ClsViagem_Passageiros)

        mLista_Passageiros = ClsViagem_Passageiros.GetViagem_PassageirosByCod(mCod_Viagem)

        For Each mPassageiro_Viagem As ClsViagem_Passageiros In mLista_Passageiros
            If mPassageiro_Viagem.Paragem_Fim = mParagem_Atual Then
                ClsViagem_Passageiros.ApagaViagem_Passageiros(mCod_Viagem, mPassageiro_Viagem.Cod_Passageiro)
            End If
        Next

        Load_Passageiros()
        ugPassageiros.Refresh()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Tempo_Espera()
    End Sub

    Private Sub UltraLiveTileView1_TileClick(sender As Object, e As TileClickEventArgs) Handles UltraLiveTileView1.TileClick
        Dim mTile1 As TileBase

        mTile1 = e.Tile

        mDestino = mTile1.Tag

        Dim mResposta As MsgBoxResult = MsgBoxResult.No

        Dim i As Integer = 0

        While mLista_P(i).Cod_Paragem <> mDestino
            i += 1
        End While

        Dim mDestino_Descritivo As String
        mDestino_Descritivo = mLista_P(i).Descritivo

        mResposta = MsgBox("Confirma " & mDestino_Descritivo & " como o destino do passageiro?", MsgBoxStyle.YesNo, "ATLAS - Impressão")

        If mResposta = MsgBoxResult.Yes Then

            Confirmar_Passageiro()
        End If

    End Sub

    Sub Confirmar_Passageiro()
        Add_Passageiro(mPassageiro_Cartao)
        xtpParagens.Enabled = False
        xtpPassageiro.Enabled = True
        XtraTabControl1.SelectedTabPage = xtpPassageiro

        'Cria_Fatura_Recibo()

        TextEditParagem.Text = ""
        TextEditParagem.Focus()
    End Sub
    Private Sub btnContinuar_Click(sender As Object, e As EventArgs) Handles btnContinuar.Click
        xtpPassageiro.Enabled = False
        XtraTabControl1.SelectedTabPage = xtpMapa

        mHora = mHora.AddSeconds(30)
        mHora_TE.Text = Format(mHora, "dd/MM HH:mm")
        Timer1.Start()
    End Sub

    Sub Cria_Fatura_Recibo(ByVal pViagem_Passageiros As ClsViagem_Passageiros)

        Dim mArtigo As New ViewArt

        Dim mPar01 As String = ClsParagens.GetParagensByCod(pViagem_Passageiros.Paragem_Inicio).Descritivo
        Dim mPar02 As String = ClsParagens.GetParagensByCod(pViagem_Passageiros.Paragem_Fim).Descritivo

        mArtigo = ViewArt.GetViewArtByCod("A001", "C")
        mArtigo.Artigo = "Bilhete de Autocarro"
        mArtigo.Preco_Unitario = pViagem_Passageiros.Preco

        Dim mTD As New ClsTipos_Doc
        mTD = ClsTipos_Doc.GetTipos_DocByCod("FR")
        Dim mDoc As New ClsDoc(mTD, mPassageiro.Cod_Passageiro, mCod_Viagem, pViagem_Passageiros.Paragem_Inicio, pViagem_Passageiros.Paragem_Fim)


        '---------------
        ' Entidade
        '---------------
        Dim mEntidade As New ClsEntidades(mPassageiro.Nome, mPassageiro.NIF, mPassageiro.email, mPassageiro.TLM)
        ClsEntidades.ModificaEntidades(mEntidade)
        mDoc.Cod_Entidade = mEntidade.Cod_Entidade
        '---------------
        ' Linhas
        '---------------
        Dim mLinha As New ClsLinhas(mDoc.Num_Doc, "0", 1, Calcula_Preco_Bilhete, 0, mArtigo, mCod_Viagem)

        mDoc.Linhas(0) = mLinha
        mDoc.Totais = New ClsTotais(mDoc.Linhas)
        mDoc.QI = ClsQI.GetQI(mDoc.Linhas)

        ClsGrava.Grava_Documento(mDoc, mTD)

        '----------------
        ' IMPRIMIR
        '----------------

        Dim mReport As New xrFAT
        Dim mQI As New xrQI

        With mQI
            .ObjectDataSource1.Parameters(0).Value = mDoc.Num_Doc
        End With

        With mReport
            .ObjectDataSource1.Parameters(0).Value = mDoc.Num_Doc
            .XrSubreport1.ReportSource = mQI
        End With

        Dim mfrm As New frmReport
        mfrm.DocumentViewer1.DocumentSource = mReport

        mfrm.ShowDialog()

    End Sub

    Friend Function Calcula_Preco_Bilhete() As Decimal
        Dim mReturn As Decimal
        Dim mVPassageiro As New ClsViagem_Passageiros
        Dim mOrdemInicio As Integer = 0
        Dim mOrdemFim As Integer = 0
        Dim mPreco_Total As Decimal = 0D


        'mVPassageiro = mLista_VPassageiros(mCount)

        For Each pVPar As ClsViagem_Paragens In mViagem.Lista_VParagens

            If pVPar.Cod_Paragem = mParagem_Atual Then mOrdemInicio = pVPar.Ordem

            If pVPar.Cod_Paragem = mDestino Then
                mOrdemFim = pVPar.Ordem
                Exit For
            End If
        Next

        Dim mKM_Passageiro As Integer = 0

        For n As Integer = mOrdemInicio - 1 To mOrdemFim - 1
            mKM_Passageiro += mViagem.Lista_VParagens(n).Num_KM
        Next

        mPreco_Total = mKM_Passageiro * 0.2
        If mPreco_Total < 2.0 Then
            mPreco_Total = 2.0
        End If

        mReturn = mPreco_Total

        Return mReturn
    End Function


End Class