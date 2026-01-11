
Public Class Form1                                                              '
    Dim time As Double = 0                                                      '
    Private random As New Random                                                '
    Private icons =                                                             '
          New List(Of String) From {"!", "!", "N", "N", ",", ",", "k", "k",     '
                                    "b", "b", "v", "v", "w", "w", "z", "z"}     '
    Private firstClicked As Label = Nothing                                     '
    Private secondClicked As Label = Nothing                                    '
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load '
        AssignIconsToSquares()                                                   '
    End Sub                                                                      '
    Private Sub AssignIconsToSquares()                                           ' assigns icons to labels in the TableLayoutPanel            
        '                                                                        '
        '                                                                        '
        For Each control In TableLayoutPanel1.Controls                           '
            Dim iconLabel = TryCast(control, Label)                              '
            If iconLabel IsNot Nothing Then                                      '
                Dim randomNumber = random.Next(icons.Count)                      '
                iconLabel.Text = icons(randomNumber)                             '
                iconLabel.ForeColor = iconLabel.BackColor                        '
                icons.RemoveAt(randomNumber)                                     '
            End If                                                               '
        Next                                                                     '
        '                                                                        '
    End Sub
    Private Sub label_Click(ByVal sender As System.Object,
                            ByVal e As System.EventArgs) Handles Label9.Click,
        Label8.Click, Label7.Click, Label6.Click, Label5.Click, Label4.Click,
        Label3.Click, Label2.Click, Label16.Click, Label15.Click, Label14.Click,
        Label13.Click, Label12.Click, Label11.Click, Label10.Click, Label1.Click


        If Timer1.Enabled Then Exit Sub 'you cant play if thecooldown is on -- so u have alrady picked 2 

        Dim clickedLabel = TryCast(sender, Label)

        If clickedLabel IsNot Nothing Then

            If clickedLabel.ForeColor = Color.Black Then Exit Sub 'youve already clicked this icon

            If firstClicked Is Nothing Then 'first icon picked
                firstClicked = clickedLabel 'set icon as first icon
                firstClicked.ForeColor = Color.Black 'show icon
                Exit Sub
            End If


            secondClicked = clickedLabel 'second icon picked
            secondClicked.ForeColor = Color.Black 'show icon
            CheckForWinner() 'check if the player has won
            If firstClicked.Text = secondClicked.Text Then
                firstClicked = Nothing
                secondClicked = Nothing
                Exit Sub
            End If

            Timer1.Start() '2 non matching icons picked start timer to hide in 3/4 second
        End If

    End Sub

    Private Sub Timer1_Tick() Handles Timer1.Tick


        Timer1.Stop() 'stop timer as time is over


        firstClicked.ForeColor = firstClicked.BackColor 'hide icons
        secondClicked.ForeColor = secondClicked.BackColor


        firstClicked = Nothing
        secondClicked = Nothing

    End Sub
    Private Sub CheckForWinner()


        For Each control In TableLayoutPanel1.Controls 'check if all icons are matched
            Dim iconLabel = TryCast(control, Label)
            If iconLabel IsNot Nothing AndAlso
               iconLabel.ForeColor = iconLabel.BackColor Then Exit Sub
        Next

        'no return means all icons are matched
        MessageBox.Show("You matched all the icons!", "Congratulations") 'win message
        Close()

    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        time = time + 0.01
        Label17.Text = "Time: " & time.ToString() & " seconds"
    End Sub
End Class
