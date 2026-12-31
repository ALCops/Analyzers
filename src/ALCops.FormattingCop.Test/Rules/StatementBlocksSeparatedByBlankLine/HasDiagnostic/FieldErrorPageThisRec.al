page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        Message('Start');
        [|this|].Rec.FieldError(this.Rec."No.");
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
