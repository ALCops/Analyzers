page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            field(MyControl; MyValue)
            {
                Visible = not [|IsVisible|];
                Editable = not [|IsEditable|];
            }
        }
    }

    var
        IsVisible: Boolean;
        IsEditable: Boolean;
        MyValue: Integer;
}
