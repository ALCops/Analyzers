codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyPage: Page MyPage)
    var
        MyRecord: Record MyTable;
    begin
        MyPage.GetRecord(MyRecord);
        MyRecord.CheckSetup();
        repeat
            [|MyRecord.CalcFields(MyFlowField)|];
        until MyRecord.Next() = 0;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }

    procedure CheckSetup()
    begin
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
}
