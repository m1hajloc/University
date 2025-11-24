using UniversityBridgeTable.Context;

namespace UniversityBridgeTable.Services
{
    public class UniversityEntityBridgeService
    {
        public readonly UniversityContext _context;

        public UniversityEntityBridgeService(UniversityContext context)
        {
            _context = context;
        }
    }
}
