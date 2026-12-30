table 50100 ScanFailure
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

table 50101 MyTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = scanfailure;
        }
    }

    var
        [|scanfailure|]: Record ScanFailure;
}
