using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace PeopleProject.Tests
{
    [TestFixture]
    internal class PeopleProjectTest
    {
        void SetUp(People people)
        {
            people.UjSzemely(1);
            people.UjSzemely(10);
            people.UjSzemely(20);
            people.UjSzemely(30);
            people.UjSzemely(40);
            people.UjSzemely(50);
            people.UjSzemely(60);
            people.UjSzemely(70);
            people.UjSzemely(80);
            people.UjSzemely(90);
            people.UjSzemely(100);
        }

        [Test]
        public void AtlagEletkorErvenyes()
        {
            People people = new People();
            SetUp(people);
            double atlag = people.AtlagEletkor(10, 50);
            Assert.That(atlag, Is.EqualTo(30));
        }
        [Test]
        public void AtlagEletkorErvenyes2()
        {
            People people = new People();
            SetUp(people);
            double atlag = people.AtlagEletkor(10, 10);
            Assert.That(atlag, Is.EqualTo(10));
        }
        [Test]
        public void AtlagEletkorErvenyes3()
        {
            People people = new People();
            SetUp(people);
            double atlag = people.AtlagEletkor(0, 120);
            Assert.That(atlag, Is.EqualTo(50.090909090909093d));
        }
        [Test]
        public void AtlagEletkorErvenytelen()
        {
            People people = new People();
            SetUp(people);
            Assert.Throws<ArgumentException>(() => people.AtlagEletkor(20, 10));
        }
        [Test]
        public void AtlagEletkorErvenytelen2()
        {
            People people = new People();
            SetUp(people);
            Assert.Throws<ArgumentException>(() => people.AtlagEletkor(-1, 100));
        }
        [Test] 
        public void AtlagEletkorErvenytelen3()
        {
            People people = new People();
            Assert.Throws<InvalidOperationException>(() => people.AtlagEletkor(10, 30));
        }
    }
}
