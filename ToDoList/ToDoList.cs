using System.Data;

namespace ToDoList;

public partial class ToDoList : Form
{
    public ToDoList()
    {
        InitializeComponent();
    }

    DataTable todoList = new DataTable();
    bool isEditing = false;
    private void ToDoList_Load(object sender, EventArgs e)
    {
        todoList.Columns.Add("Title");
        todoList.Columns.Add("Describtion");

        toDoListView.DataSource = todoList;

    }

    private void newButton_Click(object sender, EventArgs e)
    {
        titleTextbox.Text = "";
        describtionTextbox.Text = "";

    }



    private void editButton_Click_1(object sender, EventArgs e)
    {
        isEditing = true;
        titleTextbox.Text = todoList.Rows[toDoListView.CurrentCell.RowIndex].ItemArray[0].ToString();
        describtionTextbox.Text = todoList.Rows[toDoListView.CurrentCell.RowIndex].ItemArray[1].ToString();
    }

    private void deleteButton_Click(object sender, EventArgs e)
    {
        try
        {
            todoList.Rows[toDoListView.CurrentCell.RowIndex].Delete();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex);
        }
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        if (isEditing)
        {
            todoList.Rows[toDoListView.CurrentCell.RowIndex]["Title"] = titleTextbox.Text;
            todoList.Rows[toDoListView.CurrentCell.RowIndex]["Describtion"] = describtionTextbox.Text;
        }
        else
        {
            todoList.Rows.Add(titleTextbox.Text, describtionTextbox.Text);
        }
        //clear fields
        titleTextbox.Text = "";
        describtionTextbox.Text = "";
        isEditing = false;
    }
}