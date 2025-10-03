'Andrew Stein
'3/1/2022
'The purpose of this program is to get the intrest info from the user and then find their eggs hatching value
Option Strict On
Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim strTotalAmountinput As String
        Dim strIntrestRateinput As String
        Dim strYearTillHatchinput As String
        Dim decTotalAmount As Decimal
        Dim dblIntrestRate As Double
        Dim intYearTillHatch As Integer
        Dim decIntrestAmount As Decimal
        Dim strGoal As String
        Dim decGoal As Decimal
        Try
            strTotalAmountinput = txtTotalSavings.Text
            strIntrestRateinput = txtIntrestRate.Text
            strYearTillHatchinput = txtYearsOfInterest.Text
            strGoal = txtGoal.Text
            decTotalAmount = Convert.ToDecimal(strTotalAmountinput)
            dblIntrestRate = Convert.ToDouble(strIntrestRateinput)
            intYearTillHatch = Convert.ToInt32(strYearTillHatchinput)
            decGoal = Convert.ToDecimal(strGoal)

            If decTotalAmount >= 0 AndAlso dblIntrestRate >= 0 AndAlso intYearTillHatch >= 0 Then
                For intloopcounter = 1 To intYearTillHatch
                    decIntrestAmount = Convert.ToDecimal(decTotalAmount * (dblIntrestRate / 100))
                    decTotalAmount += decIntrestAmount
                    lstOutputList.Items.Add(decTotalAmount.ToString("C"))
                Next
                If decTotalAmount >= decGoal Then
                    MsgBox("You will reach your goal of " & decGoal.ToString("C"))
                Else
                    MsgBox("You won't reach your goal of " & decGoal.ToString("C"))
                End If
            Else
                MsgBox("Please enter a value greater than or equal to 0")
            End If
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a numeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        lstOutputList.Items.Clear()
        txtGoal.Clear()
        txtIntrestRate.Clear()
        txtTotalSavings.Clear()
        txtYearsOfInterest.Clear()
    End Sub
End Class
