page 50100 MyPage
{
    SourceTable = MyTable;
}

pageextension 50101 MyPageExtension extends MyPage
{
    procedure MyProcedure()
    begin
        Message('Start');
        [|FieldError|]("No.");
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
