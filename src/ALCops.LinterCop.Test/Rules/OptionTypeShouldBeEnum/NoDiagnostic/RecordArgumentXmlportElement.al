xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; "Dep Table")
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
