table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyTableParam: Record MyTable)
    begin
    end;
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterInitRecord()
                begin
                    MyElement.MyProcedure([|OtherElement|]);
                end;
            }
            tableelement(OtherElement; MyTable) { }
        }
    }
}
