Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Imports MySql.Data.MySqlClient

Public Class Form2

    Dim conn As New MySqlConnection("server=localhost;user id=root;password=;database=employee payroll db")

    Dim activeGroupBox As GroupBox

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        ' Hide all GroupBoxes when Form2 loads
        GroupBox1.Visible = False
        GroupBox2.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False



    End Sub

    Private Sub Form2_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.B Then
            Dim f1 As New Form1
            f1.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        GroupBox1.Location = New Point(50, 10)

        GroupBox2.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        ' Show only GroupBox1

        GroupBox1.Visible = True

        GroupBox1.Visible = True
        Timer1.Start()
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        GroupBox3.Location = New Point(50, 10)

        GroupBox1.Visible = False
        GroupBox2.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        ' Show only GroupBox3

        GroupBox3.Visible = True
        Timer1.Start()
    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs) Handles Label17.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        ' Position and show GroupBox2
        GroupBox2.Location = New Point(50, 10)
        GroupBox2.Visible = True
        Timer1.Start()

        ' Hide other groupboxes

        GroupBox1.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

    End Sub


    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        GroupBox4.Location = New Point(50, 10)
        GroupBox1.Visible = False
        GroupBox3.Visible = False
        GroupBox2.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        ' Show only GroupBox4

        GroupBox4.Visible = True
        Timer1.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        GroupBox5.Location = New Point(50, 10)
        GroupBox1.Visible = False
        GroupBox3.Visible = False
        GroupBox2.Visible = False
        GroupBox4.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        ' Show only GroupBox5

        GroupBox5.Visible = True
        Timer1.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        GroupBox6.Location = New Point(50, 10)
        GroupBox1.Visible = False
        GroupBox2.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        ' Show only GroupBox6

        GroupBox6.Visible = True
        Timer1.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        GroupBox7.Location = New Point(50, 10)
        GroupBox1.Visible = False
        GroupBox2.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox8.Visible = False
        ' Show only GroupBox7

        GroupBox7.Visible = True
        Timer1.Start()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        GroupBox8.Location = New Point(50, 10)
        GroupBox1.Visible = False
        GroupBox3.Visible = False
        GroupBox2.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox7.Visible = False
        GroupBox6.Visible = False

        ' Show only GroupBox8

        GroupBox8.Visible = True
        Timer1.Start()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs)

        Try
            conn.Open()

            ' Save to employees table (GroupBox1)
            Dim cmdEmp As New MySqlCommand("INSERT INTO employees (employee_id, full_name, gender, birth_date, civil_status, contact_number, address, position_id, employement_status, date_hired) VALUES (@id, @name, @gender, @birth, @status, @contact, @address, @posid, @empstatus, @hired)", conn)
            cmdEmp.Parameters.AddWithValue("@id", TextBox1.Text)                          ' employee_id
            cmdEmp.Parameters.AddWithValue("@name", TextBox2.Text)                        ' full_name
            cmdEmp.Parameters.AddWithValue("@gender", ComboBox1.Text)                     ' gender
            cmdEmp.Parameters.AddWithValue("@birth", DateTimePicker1.Value.ToString("yyyy-MM-dd")) ' birth_date
            cmdEmp.Parameters.AddWithValue("@status", ComboBox2.Text)                     ' civil_status
            cmdEmp.Parameters.AddWithValue("@contact", TextBox6.Text)                     ' contact_number
            cmdEmp.Parameters.AddWithValue("@address", TextBox8.Text)                     ' address
            cmdEmp.Parameters.AddWithValue("@posid", TextBox9.Text)                       ' position_id
            cmdEmp.Parameters.AddWithValue("@empstatus", ComboBox5.Text)                 ' employment_status
            cmdEmp.Parameters.AddWithValue("@hired", DateTimePicker2.Value.ToString("yyyy-MM-dd")) ' date_hired

            cmdEmp.ExecuteNonQuery()

            ' Save to position table (GroupBox2)
            Dim cmdPos As New MySqlCommand("INSERT INTO position (position_id, title, description, base_salary) VALUES (@posid, @title, @desc, @salary)", conn)
            cmdPos.Parameters.AddWithValue("@posid", TextBox13.Text)
            cmdPos.Parameters.AddWithValue("@title", TextBox14.Text)
            cmdPos.Parameters.AddWithValue("@desc", TextBox15.Text)
            cmdPos.Parameters.AddWithValue("@salary", TextBox16.Text)
            cmdPos.ExecuteNonQuery()

            ' Save to department table (GroupBox3)
            Dim cmdDept As New MySqlCommand("INSERT INTO department (department_id, name, manager_id) VALUES (@deptid, @deptname, @manager)", conn)
            cmdDept.Parameters.AddWithValue("@deptid", TextBox17.Text)
            cmdDept.Parameters.AddWithValue("@deptname", TextBox18.Text)
            cmdDept.Parameters.AddWithValue("@manager", TextBox19.Text)
            cmdDept.ExecuteNonQuery()

            ' Save to attendance table (GroupBox4)
            Dim cmdAtt As New MySqlCommand("INSERT INTO attendance (attendance_id, employee_id, date, time_in, time_out, status) VALUES (@aid, @eid, @date, @in, @out, @status)", conn)
            cmdAtt.Parameters.AddWithValue("@aid", TextBox20.Text)
            cmdAtt.Parameters.AddWithValue("@eid", TextBox21.Text)
            cmdAtt.Parameters.AddWithValue("@date", DateTimePicker3.Value.ToString("yyyy-MM-dd"))
            cmdAtt.Parameters.AddWithValue("@in", TextBox23.Text)
            cmdAtt.Parameters.AddWithValue("@out", TextBox24.Text)
            cmdAtt.Parameters.AddWithValue("@status", ComboBox3.Text)
            cmdAtt.ExecuteNonQuery()

            ' Save to payroll table (GroupBox5)
            Dim cmdPay As New MySqlCommand("INSERT INTO payroll (payroll_id, employee_id, pay_period_start_date, pay_period_end_date, basic_pay, overtime_pay, allowances, deductions, net_pay, release_date) VALUES (@pid, @eid, @start, @end, @basic, @ot, @allow, @deduct, @net, @release)", conn)
            cmdPay.Parameters.AddWithValue("@pid", TextBox26.Text)
            cmdPay.Parameters.AddWithValue("@eid", TextBox27.Text)
            cmdPay.Parameters.AddWithValue("@start", DateTimePicker5.Value.ToString("yyyy-MM-dd"))
            cmdPay.Parameters.AddWithValue("@end", DateTimePicker6.Value.ToString("yyyy-MM-dd"))
            cmdPay.Parameters.AddWithValue("@basic", TextBox30.Text)
            cmdPay.Parameters.AddWithValue("@ot", TextBox31.Text)
            cmdPay.Parameters.AddWithValue("@allow", TextBox32.Text)
            cmdPay.Parameters.AddWithValue("@deduct", TextBox33.Text)
            cmdPay.Parameters.AddWithValue("@net", TextBox34.Text)
            cmdPay.Parameters.AddWithValue("@release", DateTimePicker4.Value.ToString("yyyy-MM-dd"))
            cmdPay.ExecuteNonQuery()

            ' Save to deductions table (GroupBox6)
            Dim cmdDeduct As New MySqlCommand("INSERT INTO deductions (deduction_id, employee_id, sss_contribution, philhealth, pagibig, tax, loan_id) VALUES (@did, @eid, @sss, @phil, @pagibig, @tax, @loan)", conn)
            cmdDeduct.Parameters.AddWithValue("@did", TextBox36.Text)
            cmdDeduct.Parameters.AddWithValue("@eid", TextBox37.Text)
            cmdDeduct.Parameters.AddWithValue("@sss", TextBox38.Text)
            cmdDeduct.Parameters.AddWithValue("@phil", TextBox39.Text)
            cmdDeduct.Parameters.AddWithValue("@pagibig", TextBox40.Text)
            cmdDeduct.Parameters.AddWithValue("@tax", TextBox41.Text)
            cmdDeduct.Parameters.AddWithValue("@loan", TextBox42.Text)
            cmdDeduct.ExecuteNonQuery()

            ' Save to loan table (GroupBox7)
            Dim cmdLoan As New MySqlCommand("INSERT INTO loan (loan_id, employee_id, loan_type, amount, monthly_payment, start_date, end_date, status) VALUES (@lid, @eid, @type, @amount, @monthly, @start, @end, @status)", conn)
            cmdLoan.Parameters.AddWithValue("@lid", TextBox52.Text)
            cmdLoan.Parameters.AddWithValue("@eid", TextBox51.Text)
            cmdLoan.Parameters.AddWithValue("@type", TextBox50.Text)
            cmdLoan.Parameters.AddWithValue("@amount", TextBox49.Text)
            cmdLoan.Parameters.AddWithValue("@monthly", TextBox48.Text)
            cmdLoan.Parameters.AddWithValue("@start", DateTimePicker7.Value.ToString("yyyy-MM-dd"))
            cmdLoan.Parameters.AddWithValue("@end", DateTimePicker8.Value.ToString("yyyy-MM-dd"))
            cmdLoan.Parameters.AddWithValue("@status", TextBox43.Text)
            cmdLoan.ExecuteNonQuery()

            ' Save to benefits table (GroupBox8)
            Dim cmdBenefit As New MySqlCommand("INSERT INTO benefits (benefit_id, employee_id, benefit_type, amount, frequency, start_date, end_date, status) VALUES (@bid, @eid, @type, @amount, @freq, @start, @end, @status)", conn)
            cmdBenefit.Parameters.AddWithValue("@bid", TextBox58.Text)
            cmdBenefit.Parameters.AddWithValue("@eid", TextBox57.Text)
            cmdBenefit.Parameters.AddWithValue("@type", TextBox56.Text)
            cmdBenefit.Parameters.AddWithValue("@amount", TextBox54.Text)
            cmdBenefit.Parameters.AddWithValue("@freq", TextBox55.Text)
            cmdBenefit.Parameters.AddWithValue("@start", DateTimePicker9.Value.ToString("yyyy-MM-dd"))
            cmdBenefit.Parameters.AddWithValue("@end", DateTimePicker10.Value.ToString("yyyy-MM-dd"))
            cmdBenefit.Parameters.AddWithValue("@status", ComboBox4.Text)
            cmdBenefit.ExecuteNonQuery()

            MessageBox.Show("All data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try


    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Try
            conn.Open()

            ' Check if employee already exists
            Dim checkCmd As New MySqlCommand("SELECT COUNT(*) FROM employees WHERE employee_id = @id", conn)
            checkCmd.Parameters.AddWithValue("@id", TextBox1.Text)
            Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            If exists = 0 Then
                ' INSERT new employee (excluding employment_status)
                Dim insertCmd As New MySqlCommand("INSERT INTO employees (employee_id, full_name, gender, birth_date, civil_status, contact_number, address, position_id, date_hired) VALUES (@id, @name, @gender, @birth, @status, @contact, @address, @posid, @hired)", conn)
                insertCmd.Parameters.AddWithValue("@id", TextBox1.Text)
                insertCmd.Parameters.AddWithValue("@name", TextBox2.Text)
                insertCmd.Parameters.AddWithValue("@gender", ComboBox1.Text)
                insertCmd.Parameters.AddWithValue("@birth", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                insertCmd.Parameters.AddWithValue("@status", ComboBox2.Text)
                insertCmd.Parameters.AddWithValue("@contact", TextBox6.Text)
                insertCmd.Parameters.AddWithValue("@address", TextBox8.Text)
                insertCmd.Parameters.AddWithValue("@posid", TextBox9.Text)
                insertCmd.Parameters.AddWithValue("@hired", DateTimePicker2.Value.ToString("yyyy-MM-dd"))
                insertCmd.ExecuteNonQuery()
                MessageBox.Show("New employee added successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ' UPDATE existing employee (excluding employment_status)
                Dim updateCmd As New MySqlCommand("UPDATE employees SET full_name=@name, gender=@gender, birth_date=@birth, civil_status=@status, contact_number=@contact, address=@address, position_id=@posid, date_hired=@hired WHERE employee_id=@id", conn)
                updateCmd.Parameters.AddWithValue("@id", TextBox1.Text)
                updateCmd.Parameters.AddWithValue("@name", TextBox2.Text)
                updateCmd.Parameters.AddWithValue("@gender", ComboBox1.Text)
                updateCmd.Parameters.AddWithValue("@birth", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                updateCmd.Parameters.AddWithValue("@status", ComboBox2.Text)
                updateCmd.Parameters.AddWithValue("@contact", TextBox6.Text)
                updateCmd.Parameters.AddWithValue("@address", TextBox8.Text)
                updateCmd.Parameters.AddWithValue("@posid", TextBox9.Text)
                updateCmd.Parameters.AddWithValue("@hired", DateTimePicker2.Value.ToString("yyyy-MM-dd"))
                updateCmd.ExecuteNonQuery()
                MessageBox.Show("Employee information updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            ' Refresh DataGridView1
            Dim query As String = "SELECT * FROM employees"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click

        Try
            conn.Open()

            ' Save to position table (GroupBox2)
            Dim cmdPos As New MySqlCommand("INSERT INTO position (position_id, title, description, base_salary) VALUES (@posid, @title, @desc, @salary)", conn)
            cmdPos.Parameters.AddWithValue("@posid", TextBox13.Text)
            cmdPos.Parameters.AddWithValue("@title", TextBox14.Text)
            cmdPos.Parameters.AddWithValue("@desc", TextBox15.Text)
            cmdPos.Parameters.AddWithValue("@salary", TextBox16.Text)
            cmdPos.ExecuteNonQuery()

            ' Load updated position data into DataGridView2
            Dim query As String = "SELECT * FROM position"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table

            MessageBox.Show("Position saved and displayed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click

        Try
            conn.Open()

            ' Save to loan table (GroupBox7)
            Dim cmdLoan As New MySqlCommand("INSERT INTO loan (loan_id, employee_id, loan_type, amount, monthly_payment, start_date, end_date, status) VALUES (@lid, @eid, @type, @amount, @monthly, @start, @end, @status)", conn)
            cmdLoan.Parameters.AddWithValue("@lid", TextBox52.Text)
            cmdLoan.Parameters.AddWithValue("@eid", TextBox51.Text)
            cmdLoan.Parameters.AddWithValue("@type", TextBox50.Text)
            cmdLoan.Parameters.AddWithValue("@amount", TextBox49.Text)
            cmdLoan.Parameters.AddWithValue("@monthly", TextBox48.Text)
            cmdLoan.Parameters.AddWithValue("@start", DateTimePicker7.Value.ToString("yyyy-MM-dd"))
            cmdLoan.Parameters.AddWithValue("@end", DateTimePicker8.Value.ToString("yyyy-MM-dd"))
            cmdLoan.Parameters.AddWithValue("@status", TextBox43.Text)
            cmdLoan.ExecuteNonQuery()

            ' Load updated loan data into DataGridView3
            Dim query As String = "SELECT * FROM loan"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table

            MessageBox.Show("Loan saved and displayed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click

        Try
            conn.Open()

            ' Save to payroll table (GroupBox5) — excluding pay_period_start_date and pay_period_end_date
            Dim cmdPay As New MySqlCommand("INSERT INTO payroll (payroll_id, employee_id, basic_pay, overtime_pay, allowances, deductions, net_pay, release_date) VALUES (@pid, @eid, @basic, @ot, @allow, @deduct, @net, @release)", conn)
            cmdPay.Parameters.AddWithValue("@pid", TextBox26.Text)
            cmdPay.Parameters.AddWithValue("@eid", TextBox27.Text)
            cmdPay.Parameters.AddWithValue("@basic", TextBox30.Text)
            cmdPay.Parameters.AddWithValue("@ot", TextBox31.Text)
            cmdPay.Parameters.AddWithValue("@allow", TextBox32.Text)
            cmdPay.Parameters.AddWithValue("@deduct", TextBox33.Text)
            cmdPay.Parameters.AddWithValue("@net", TextBox34.Text)
            cmdPay.Parameters.AddWithValue("@release", DateTimePicker4.Value.ToString("yyyy-MM-dd"))
            cmdPay.ExecuteNonQuery()

            ' Load updated payroll data into DataGridView4
            Dim query As String = "SELECT * FROM payroll"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table

            MessageBox.Show("Payroll saved and displayed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Hide all other GroupBoxes except GroupBox1
        GroupBox2.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        GroupBox1.Location = New Point(50, 10)
        GroupBox1.Visible = True

        ' Load selected row data into GroupBox1 fields
        Dim row As DataGridViewRow = DataGridView1.SelectedRows(0)

        TextBox1.Text = row.Cells("employee_id").Value.ToString()
        TextBox2.Text = row.Cells("full_name").Value.ToString()
        ComboBox1.Text = row.Cells("gender").Value.ToString()
        DateTimePicker1.Value = Convert.ToDateTime(row.Cells("birth_date").Value)
        ComboBox2.Text = row.Cells("civil_status").Value.ToString()
        TextBox6.Text = row.Cells("contact_number").Value.ToString()
        TextBox8.Text = row.Cells("address").Value.ToString()
        TextBox9.Text = row.Cells("position_id").Value.ToString()
        DateTimePicker2.Value = Convert.ToDateTime(row.Cells("date_hired").Value)
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Hide all other GroupBoxes except GroupBox1
        GroupBox2.Visible = False
        GroupBox3.Visible = False
        GroupBox4.Visible = False
        GroupBox5.Visible = False
        GroupBox6.Visible = False
        GroupBox7.Visible = False
        GroupBox8.Visible = False

        GroupBox1.Location = New Point(50, 10)

        GroupBox1.Visible = True

        ' Load employee_id from selected row
        Dim row As DataGridViewRow = DataGridView1.SelectedRows(0)
        TextBox1.Text = row.Cells("employee_id").Value.ToString()

        ' Clear all other fields in GroupBox1
        TextBox2.Clear()         ' full_name
        ComboBox1.SelectedIndex = -1   ' gender
        DateTimePicker1.Value = Date.Today
        ComboBox2.SelectedIndex = -1   ' civil_status
        TextBox6.Clear()         ' contact_number
        TextBox8.Clear()         ' address
        TextBox9.Clear()         ' position_id
        TextBox10.Clear()
        DateTimePicker2.Value = Date.Today

    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click


        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim employeeId As String = selectedRow.Cells("employee_id").Value.ToString()

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirm = DialogResult.Yes Then
            Try
                conn.Open()

                Dim cmdDelete As New MySqlCommand("DELETE FROM employees WHERE employee_id = @id", conn)
                cmdDelete.Parameters.AddWithValue("@id", employeeId)
                cmdDelete.ExecuteNonQuery()

                ' Refresh DataGridView1
                Dim query As String = "SELECT * FROM employees"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table

                MessageBox.Show("Employee deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If

    End Sub

    Private Sub Button9_Click_1(sender As Object, e As EventArgs) Handles Button9.Click
        Try
            conn.Open()

            Dim query As String = "SELECT * FROM employees"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)

            DataGridView1.DataSource = table

            MessageBox.Show("Employee records loaded successfully!", "Display", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Load Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try

    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Dim searchText As String = TextBox3.Text.Trim().ToLower()
        Dim matchCount As Integer = 0

        ' Clear previous selections
        DataGridView1.ClearSelection()

        ' Loop through rows to find partial matches in the "full_name" column
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("full_name").Value IsNot Nothing Then
                Dim fullName As String = row.Cells("full_name").Value.ToString().ToLower()
                If fullName.Contains(searchText) Then
                    row.Selected = True
                    matchCount += 1
                End If
            End If
        Next

        ' Scroll to first match if any
        If matchCount > 0 Then
            For Each row As DataGridViewRow In DataGridView1.SelectedRows
                DataGridView1.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            Next
            MessageBox.Show(matchCount & " match(es) found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("No matching name found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

End Class
