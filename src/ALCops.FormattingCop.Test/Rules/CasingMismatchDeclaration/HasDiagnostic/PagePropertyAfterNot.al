page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            field(MyControl; MyValue)
            {
                Visible = not [|isvisible|];
                Editable = not [|iseditable|];
            }
        }
    }

    var
        IsVisible: Boolean;
        IsEditable: Boolean;
        MyValue: Integer;
}
