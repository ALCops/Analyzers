xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|MyElement.ReadIsolation := IsolationLevel::ReadCommitted;|]
                    [|MyElement.SetValue := 5;|]
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
