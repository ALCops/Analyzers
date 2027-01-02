page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            part(MyPart; MySubpage) { }
        }
    }

    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        CurrPage.MyPart.Page.GetRecord(MyRecord);
        MyRecord.CheckSetup();
        repeat
            [|MyRecord.CalcFields(MyFlowField)|];
        until MyRecord.Next() = 0;
    end;
}

page 50101 MySubpage
{
    PageType = ListPart;
    SourceTable = MyTable;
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
