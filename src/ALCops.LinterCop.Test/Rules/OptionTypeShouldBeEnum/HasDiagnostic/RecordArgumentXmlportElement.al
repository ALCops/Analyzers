xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnPreXmlItem()
                var
                    [|ProcMode|]: Option "None","Allow deletion",Match;
                    [|FilterMode|]: Option "None","Allow deletion",Match;
                begin
                    MyElement.SetMode(ProcMode);
                    MyElement.SetRange(Mode, FilterMode);
                end;
            }
        }
    }
}

table 50150 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; Mode; Integer) { }
    }

    procedure SetMode(Mode: Integer)
    begin
    end;
}
