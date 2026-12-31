pageextension 50100 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    var
        MyValue: Text;
    begin
        Rec.SetFilter(MyField, [|'*%1*'|], MyValue);
        Rec.SetFilter(MyField, [|'@%1'|], MyValue);
        Rec.SetFilter(MyField, [|'?%1'|], MyValue);
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}