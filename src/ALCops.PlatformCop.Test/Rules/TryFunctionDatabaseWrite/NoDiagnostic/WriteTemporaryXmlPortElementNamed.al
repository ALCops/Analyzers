xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                UseTemporary = true;
            }
        }
    }

    [TryFunction]
    procedure TryWork()
    begin
        [|MyElement.Insert()|];
        [|MyElement.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
